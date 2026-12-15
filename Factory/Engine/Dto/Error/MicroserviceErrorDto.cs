namespace Factory.Engine.Dto.Error
{
    // IN : error from a microservice
    //      service validation : [ { "memberNames": [ "LastName" ], "errorMessage": "..." } ]
    //      not found : { "message": "..." }
    public class MicroserviceErrorDto
    {
        public List<string>? MemberNames { get; set; }
        public string? ErrorMessage { get; set; }
        public string? Message { get; set; }
    }
}