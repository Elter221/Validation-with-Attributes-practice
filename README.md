# Validation service

A advanced level task for practicing reflection and attributes.

After completing this tis task, you will be able to:
    - query the metadata for types within an assembly at run time;
    - use common predefined attributes;
    - сreate simple custom attributes;
    - query attribute information at run time.

Before starting the task learn how to use `Task`/`Task<TResult>` classes and `async/await` key words in C#.

Estimated time to complete the task: 6h.

## Task Description

 - Review the articles
    - [Reflection (C#)](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/reflection)
    - [Attributes (C#)](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/attributes/).
- Develop a custom validation attributes (Don't use [ValidationAttribute](https://docs.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.validationattribute?view=net-6.0)) for a fields and properties only
    - `StringLengthAttribute` wich specifies the minimum and maximum length of characters that are allowed in a data field;
    - `RequiredAttribute` wich specifies that a data field value is required;
    - `RangeAttribute` wich specifies the numeric range constraints for the value of a data field. 
- Develop a validation service class for a objects validation of any type `T`. 
    - The method `IsValid` of validation service return true if incoming object is valid and false overwise.
    - If the incoming in `IsValid` method object is invalid, the validation service provides information about the error messages registered for this object. 

    ![](/Attributes.png) 
    
- Develop unit tests for attributes and service.
 - Compare synchronous and asynchronous implementations of the methods. Make inferences about usage preference.

