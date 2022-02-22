# Validation service

- Develop a custom validation attributes (Don't use [ValidationAttribute](https://docs.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.validationattribute?view=net-6.0)) for a fields and properties only
    - `StringLengthAttribute` wich specifies the minimum and maximum length of characters that are allowed in a data field;
    - `RequiredAttribute` wich specifies that a data field value is required;
    - `RangeAttribute` wich specifies the numeric range constraints for the value of a data field. 
- Develop a validation service class for a objects validation of any type `T`. 
    - The method `IsValid` of validation service return true if incoming object is valid and false overwise.
    - If the incoming in `IsValid` method object is invalid, the validation service provides information about the error messages registered for this object. 

    ![](/Attributes.png) 
    
- Develop unit tests for attributes and service.
