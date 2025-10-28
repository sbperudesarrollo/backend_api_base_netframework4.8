using Domain.Response;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace Backend_API_Proyecto.Handlers
{
    public class ResponseWrappingHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = await base.SendAsync(request, cancellationToken);

            return BuildApiResponse(request, response);
        }

        private HttpResponseMessage BuildApiResponse(HttpRequestMessage request, HttpResponseMessage response)
        {
            object content;
            List<string> modelStateErrors = new List<string>();
            if (response.IsSuccessStatusCode)
            {
                return response;
            }
            response.TryGetContentValue(out content);
            if (/*response.TryGetContentValue(out content) && */!response.IsSuccessStatusCode)
            {

                HttpError error = content as HttpError;

                if (error != null)
                {
                    content = null; //We have errors, so don't return any content
                    // If ModelState is not valid
                    if (error.ModelState != null)
                    {
                        //Read as string
                        var httpErrorObject = response.Content.ReadAsStringAsync().Result;

                        //Convert to anonymous object
                        var anonymousErrorObject = new { message = "", ModelState = new Dictionary<string, string[]>() };

                        // Deserialize anonymous object
                        var deserializedErrorObject = JsonConvert.DeserializeAnonymousType(httpErrorObject, anonymousErrorObject);

                        // Get error messages from ModelState object
                        var modelStateValues = deserializedErrorObject.ModelState.Select(kvp => string.Join(". ", kvp.Value));

                        for (int i = 0; i < modelStateValues.Count(); i++)
                        {
                            modelStateErrors.Add(modelStateValues.ElementAt(i));
                        }
                    }
                    else
                    {
                        if (error.Count > 0)
                        {
                            foreach (var err in error)
                            {
                                var mensajes = err.Value.ToString();

                                if (mensajes.Contains("$"))
                                {
                                    string[] list_error = mensajes.Split('$');
                                    foreach (var mensaje in list_error)
                                    {
                                        modelStateErrors.Add(mensaje);
                                    }
                                }
                                else
                                {
                                    modelStateErrors.Add(err.Value.ToString());
                                }

                            }

                        }
                    }

                }
                else
                {
                    modelStateErrors.Add(response.StatusCode + " " + response.ToString());
                }
            }

            var newResponse = request.CreateResponse(response.StatusCode, new ResponsePackageDto(content, modelStateErrors));

            foreach (var header in response.Headers) //Add back the response headers
            {
                newResponse.Headers.Add(header.Key, header.Value);
            }

            return newResponse;
        }
    }
}