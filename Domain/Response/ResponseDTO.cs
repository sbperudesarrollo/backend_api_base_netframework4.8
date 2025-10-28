using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Response
{
    public class ResponseErrorDto
    {
        public int code { get; set; }
        public List<string> messages { get; set; }
    }
    public class ResponseDto
    {
        public int code { get; set; }
        public string messages { get; set; }
    }

    public class ResponsePackageDto
    {
        public List<string> Errors { get; set; }

        public object Result { get; set; }
        public ResponsePackageDto(object result, List<string> errors)
        {
            Errors = errors;
            Result = result;
        }
    }
}
