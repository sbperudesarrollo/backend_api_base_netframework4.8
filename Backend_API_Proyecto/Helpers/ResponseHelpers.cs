using System.Web.Http.ModelBinding;
using System.Collections.Generic;
using Newtonsoft.Json;
using Domain.Response;

namespace Backend_API_Proyecto
{
    public class ResponseHelpers
    {
        public string responseError(ModelStateDictionary omodelState)
        {
            List<string> errorMessages = new List<string>();
            List<ResponseErrorDto> responseObj = new List<ResponseErrorDto>();
            
            foreach (var state in omodelState)
            {
                foreach (var error in state.Value.Errors)
                {
                    errorMessages.Add(error.ErrorMessage??error.Exception.ToString());
                }

            }
            responseObj.Add(new ResponseErrorDto
            {
                code = 33,
                messages = errorMessages
            });

            string jsonResponse = JsonConvert.SerializeObject(responseObj);

            return jsonResponse;
        }

        public List<ResponseDto> responseOk(string message)
        {
            List<ResponseDto> responseObj = new List<ResponseDto>();
            
                    responseObj.Add(new ResponseDto
                    {
                        code = 22,
                        messages = message.ToString()
                    });
               

            string jsonResponse = JsonConvert.SerializeObject(responseObj);

            return responseObj;
        }

    }
}