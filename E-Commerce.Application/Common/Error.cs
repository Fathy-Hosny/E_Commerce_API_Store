using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Common
{
    public record Error(string Code, string Description, ErrorType ErrorTyp = ErrorType.Failure)
    {
        public static Error Failure(string code= "General.Failer", string description = "General Failer Has Occurred")=>new (code, description,ErrorType.Failure);
        public static Error Validation(string code= "General.Validation", string description = "General Validation Error Has Occurred") =>new (code, description,ErrorType.Validation);
        public static Error NotFound(string code= "General.NotFound", string description = "General NotFound Error Has Occurred") =>new (code, description,ErrorType.NotFound);
        public static Error Confilct(string code= "General.Confilct", string description = "General Confilct Error Has Occurred") =>new (code, description,ErrorType.Confilct);
        public static Error Unauthorized(string code= "General.Unauthorized", string description = "General Unauthorized Error Has Occurred") =>new (code, description,ErrorType.Unauthorized);
        public static Error Forbidden(string code= "General.Forbidden", string description = "General Forbidden Error Has Occurred") =>new (code, description,ErrorType.Forbidden);
        public static Error InvalidCredentials(string code= "General.InvalidCredentials", string description = "General InvalidCredentials Error Has Occurred") =>new (code, description,ErrorType.InvalidCredentials);
    }

    public enum ErrorType
    {
        Failure = 0,
        Validation = 1,
        NotFound = 2,
        Confilct = 3,
        Unauthorized = 4,
        Forbidden = 5,
        InvalidCredentials = 6
    }
}
