# Boiler controller system

## Purpose

The purpose of the this HLD is implement design for boiler controller system

## Architecture Overview

When a user starts the application,first they have to toggle the boiler switch to close.
Then they have to reset the status of the boiler to ready. After that the user can start the sequence of the boiler.
For 10 seconds Pre purge phase is executed. Then for 10 seconds Ignition phase id execute. then the boiler goes into operational status. only when the boiler is operational status the user will be able to stop the boiler.

## Folder Structure

ContactManager

    ├── Program.cs                
    ├── Models/
     └── Boiler.cs  
    ├── Interface/
     └── ILogger.cs
    ├── Constants/
     └── TimeConstant.cs  
    ├── Enums/
     └── BoilerStatus.cs
     └── Menu.cs
    ├── Utilities/
     └── BoilerUtility.cs       
     └── InputUtility.cs       
     └── OutputUtility.cs       
     └── LoggerUtility.cs       
     └── UiUtility.cs       
     └── Validator.cs       
