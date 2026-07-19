using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystemBLL.Comend
{
    public record Result(bool success, string? message= null,ResultKind Kind = ResultKind.OK)
    {
        public static Result Ok()=> new Result(true);
        public static Result Fail(string errormassage, ResultKind Kind = ResultKind.Conflict) => new Result(false,errormassage,Kind);
        public static Result NotFound(string errormassage ="Not Found") => new Result(false,errormassage, ResultKind.NotFound);
        public static Result Validation(string errormassage ) => new Result(false,errormassage, ResultKind.ValidationFailed);
    }
    public record Result<T>(bool success,T? Value, string? message = null, ResultKind Kind = ResultKind.OK)
    {
        public static Result<T> Ok(T value)=> new(true,value);
        public static Result<T> Fail(string errormassage, ResultKind Kind = ResultKind.Conflict) => new(false,default,errormassage, Kind);
        public static Result<T> NotFound(string errormassage = "Not Found") => new(false,default, errormassage, ResultKind.NotFound);


    }


    public enum ResultKind
    {
        OK,
        NotFound,
        Conflict,
        ValidationFailed,
        Forbidden

    }
}
