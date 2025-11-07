using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FIXIT.API.Helpers
{
    public class ApiValidationErrorResponse : ApiResponse
    {
        public object Error { get; set; }

        public ApiValidationErrorResponse() : base(400)
        {
        }
    }
}
