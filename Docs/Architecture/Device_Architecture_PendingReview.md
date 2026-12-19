# Device Architecture — Pending Review

> موقت — این سند شامل قواعد و تصمیم‌های معماری قدیمی است
> که هنوز در بازبینی معماری کل سیستم تعیین تکلیف نشده‌اند.
> محتوای آن نباید به‌عنوان مرجع قطعی پیاده‌سازی تلقی شود.

## 1. State Management Rules

## 2. Error Management Rules

## 3. Decision Hierarchy

## 4. Device Method Architecture

## 5. Layer Relation

## 6. Execution Flow

## 7. Workflow Pattern

## 8. Base Pattern

====================================================================
State Management Rules
====================================================================

Busy Flag:
--------------------------------------------------------------------
    - Check only in Controller
    - Set only in Controller
    - Clear only in Controller
--------------------------------------------------------------------

Internal Status
--------------------------------------------------------------------
Purpose:
    Define what the Device can do and cannot do.

Description:
    Internal Status is the main decision flag inside Device.

Used For:
    - Operation permission checks
    - State transitions
    - Recovery logic

Examples:
    INVALID         -> Device cannot operate, must be destroyed and recreated
    BASIC_LEVEL     -> Device is not associated with a valid selected modem. Only discovery and identity operations are allowed.
                        Device Number Change is only allowed in this status to prevent Device Number conflicts.
    SINGLE_DEVICE   -> Device is associated with a modem (only Select By Device Number) and can perform refresh and device-level operations.
    WORKING_MODE    -> Device can communicate with SIM and Network. SMS sending is not allowed.
    FULL_MODE       -> All operations are allowed, including Main Operation -> SMS Send

Notes:
    - Only Status Update is allowed to change Internal Status. Status Update evaluates current device information, Error Code, Flags, Counters and
        Runtime Information, then determines the next Internal Status.
    - Controller Layer must never change Internal Status directly.
    - Controller Layer methods must validate Internal Status before execution.
    - Controller Layer may only call Status Update and use the resulting Internal Status for operation permission checks.            
--------------------------------------------------------------------

Flags:
--------------------------------------------------------------------
    - Update only in Controller
--------------------------------------------------------------------

Counters:
--------------------------------------------------------------------
    - Update only in Controller
--------------------------------------------------------------------

Runtime Information:
--------------------------------------------------------------------
    - Update only in Controller
--------------------------------------------------------------------

Last Operation:
--------------------------------------------------------------------
    - Update only in Controller
--------------------------------------------------------------------

Events:
--------------------------------------------------------------------
    - Raise only in Controller
--------------------------------------------------------------------

====================================================================
Error Management Rules
====================================================================

Purpose:
    Report what happened.

Description:
    Error Code only describes the last detected error.

Examples:
    DLL_LOAD
    DLL_TIMEOUT
    DEVICE_NUMBER_GET
    IMEI
    SIM_STATUS

Notes:
    - Error Code does NOT define device state.
    - Error Code does NOT define allowed operations.
    - Error Code is used for logging, debugging and error reporting.
    - Errors may occur in any layer and set Error Code and Error Message.
    - Controller Layer is responsible for evaluating the current Error Code, Internal Status and Runtime Information, then deciding the next action.
DLL Error:
    - Generated in DllWrapper/Base
    - Processed in Controller

Validation Error:
    - Generated in Base

Workflow Error:
    - Generated in Workflow

Status Decision:
    - Generated in Controller

====================================================================
Decision Hierarchy
====================================================================
Error Code => What happened?

Internal Status => What can Device do now? What DeviceManager can request from Device?

Flags / Runtime Information => Additional Device Conditions

Controller => What action should be taken next?

====================================================================


====================================================================
Device Method Architecture
====================================================================

Common Rules :
------------------------------------------------
- Functions output only is FUNC_RESULT
- for any other outputs use ref or out parameters
- use BOOL_TYPE for boolean outputs (true , false , unkown)
- this rules about controllers -> ComplexWorkflow -> Workflow -> Execute -> Base and any Function in this road
    except Helpers
------------------------------------------------

Controller Layer
------------------------------------------------
Responsibilities:
- Busy Check
- Status Check
- Status Update
- Runtime Update
- Flag Update
- Counter Update
- Last Operation Update
- Event Trigger
- Error reset

Rules:
- Entry point of Device operations
- Only layer allowed to change Runtime State
- Only layer allowed to change Internal Status
- Only layer allowed to update Flags and Counters
- Only layer allowed to raise Events
- Only layer allowed to Reset Error
- Must call Workflow methods
- Must NOT call Base methods directly

Acceptable Operations:
- Controller -> Workflow (only 1 Workflow)
- Controller -> ComplexWorkflow (only 1 ComplexWorkflow)

NOT Acceptable Operations:
- Controller -> Execute
- Controller -> Base
- Controller -> Controller
------------------------------------------------

ComplexWorkflow Layer
------------------------------------------------
Responsibilities:
- Call multiple Workflow methods
- Sequence multiple operations
- Branch based on Workflow result
- Coordinate fallback paths
- Coordinate multi-step device operations

Acceptable Operations:
- ComplexWorkflow -> Workflow, Workflow, Workflow, ...

NOT Acceptable Operations:
- ComplexWorkflow -> Controller
- ComplexWorkflow -> ComplexWorkflow
- ComplexWorkflow -> Execute
- ComplexWorkflow -> Base
------------------------------------------------

Workflow and Execute Layer
------------------------------------------------
Responsibilities:
- Retry
- Delay
- Confirmation
- Multi-Step Operations
- Execute Sequence Control

Rules:
- May call one or more Base methods
- May call one or more Workflow methods
- May contain loops
- May contain retry logic
- May contain confirmation logic
- May contain recovery logic

Must NOT:
- Change Internal Status
- Change Runtime State
- Change Busy Flag
- Raise Events

Acceptable Operations:
- Workflow -> Execute, Execute, Execute, ...

NOT Acceptable Operations:
- Workflow -> Controller
- Workflow -> ComplexWorkflow
- Workflow -> Workflow
- Workflow -> Base

Acceptable Operations:
- Execute -> Base, Base, Base, ...

NOT Acceptable Operations:
- Execute -> Controller
- Execute -> ComplexWorkflow
- Execute -> Workflow
- Execute -> Execute
------------------------------------------------

Base Layer
------------------------------------------------
Responsibilities:
- Single Atomic Operation
- DLL Access
- Input Validation
- Output Validation
- Output Value Assignment

Rules:
- One hardware operation only
- confirmation Dll Value or Values
- No retry, No delay, No recovery
- No workflow logic

Must NOT:
- Base Layer validates DLL returned values.
- Base Layer does NOT perform multi-read confirmation.
- Multi-read confirmation belongs to Workflow Layer.
- Change Internal Status
- Change Runtime State
- Change Busy Flag
- Raise Events
------------------------------------------------

DllWrapper
------------------------------------------------
Responsibilities:
- Direct DLL Access Only

Rules:
- No Device Logic
- No Retry Logic
- No Recovery Logic
- No Status Logic
------------------------------------------------

====================================================================
Layer Relation
====================================================================

------------------------------------------------
Controller
    |----------------
    ↓               |
ComplexWorkflow     |
    ↓               ↓
Workflow         Workflow
    ↓               ↓
    Execute        Execute
    ↓               ↓
    Base            Base
    ↓               ↓
DllWrapper     DllWrapper
------------------------------------------------

------------------------------------------------
    Controller
├── Workflow
├── Workflow
└── ComplexWorkflow
        ├── Workflow
        ├── Workflow
        └── Workflow
            ├── Execute
            ├── Execute
            └── Execute
------------------------------------------------

====================================================================
Execution Flow
====================================================================

Controller
    ↓
Workflow
    ↓
Controller Update
    ↓
Event

====================================================================
Workflow Pattern
====================================================================

Workflow
    ↓
Execute
        ↓
        Base
        ↓
        Base
        ↓
        Base
    ↓
Check
    ↓
Commit Values
    ↓
Return Result

Notes:

Check:
    - Compare multiple reads
    - Compare confirmation values
    - Verify operation consistency

Commit Values:
    - Update output parameters
    - Update internal cached values

====================================================================
Base Pattern
====================================================================

Base Method
    ↓
Input Check
    ↓
DLL Call
    ↓
DLL Error Check
    ↓
Output Check
    ↓
Set Output Values
    ↓
Return Result

====================================================================
USB Selection — Vendor DLL API Limitation
====================================================================

Confirmed technical note:
    The vendor DLL functions SelectByIndex and SelectByDeviceNumber
    have a void return type.

Consequence:
    Calling either function directly does not provide confirmation
    that the requested device was actually selected. It only allows
    the caller to detect a DLL-level error, if one is reported through
    the wrapper's error mechanism.

    Therefore, successful execution of either Select function must
    not be treated as proof of successful device selection. Selection
    must be verified through a separate observable result, currently
    by reading DeviceNumber and checking the returned value.

