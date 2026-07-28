using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GymManagementSystem.BLL.Helpers.Result;

namespace GymManagementSystem.BLL.Helpers
{
    public sealed record Result(bool Success, string? Error = null, ResultKind Kind = ResultKind.Ok)
    {
        public static Result Ok()
        { return new Result(true); }
        public static Result Fail(string error, ResultKind kind = ResultKind.Conflict)
        {
            return new Result(false, error, kind);
        }
        public static Result NotFound(String error = "Not Found")
        {
            return new Result(false, error, ResultKind.NotFound);
        }
        public static Result Validation(string error)
        {
            return new Result(false, error, ResultKind.ValidatinFailed);
        }
    }
    public sealed record Result<T>(bool Success, T? Value , string? Error = null, ResultKind Kind = ResultKind.Ok)
    {
        public static Result<T> Ok(T value)
        { return new Result<T>(true, value); }
        public static Result<T> Fail(string error, ResultKind kind = ResultKind.Conflict)
        {
            return new Result<T>(false, default, error, kind);
        }
        public static Result<T> NotFound(String error = "Not Found")
        {
            return new Result<T>(false, default, error, ResultKind.NotFound);
        }
       
    } 
    public enum ResultKind
    { 
        Ok,
        NotFound,
        Conflict,
        ValidatinFailed,
        forbidden
    }
}
