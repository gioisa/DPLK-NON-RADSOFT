namespace Radsoft.DPLK.Front.Shared.Model;

public class StatusResponse
{
    public int Code { get; set; }
    public bool Succeeded { get; set; }
    public string Message { get; set; }
    public string Description { get; set; }

    public StatusResponse()
    {
        BadRequest();
    }

    public void SetMessage(string message)
    {
        Message = message;
    }

    public void OK()
    {
        Code = 200;
        Succeeded = true;
        Message = "All OK";
        Description = "";
    }

    public void OK(string message)
    {
        OK();
        Message = message;
    }

    public void BadRequest()
    {
        Code = 400;
        Succeeded = false;
        Message = "Bad Request";
        Description = "";
    }

    public void BadRequest(string message)
    {
        BadRequest();
        Message = message;
        Description = "";
    }

    public void UnAuthorized()
    {
        Code = 401;
        Succeeded = false;
        Message = "Unauthorized";
        Description = "";
    }

    public void NotAcceptable()
    {
        Code = 406;
        Succeeded = false;
        Message = "Not Acceptable";
        Description = "";
    }

    public void NotAcceptable(string message)
    {
        NotAcceptable();
        Message = message;
        Description = "";
    }

    public void UnAuthorized(string message)
    {
        UnAuthorized();
        Message = message;
        Description = "";
    }

    public void NotFound()
    {
        Code = 404;
        Succeeded = false;
        Message = "Not Found";
    }

    public void NotFound(string message)
    {
        NotFound();
        Message = message;
        Description = "";
    }

    public void Error(string message, string description)
    {
        Code = 500;
        Succeeded = false;
        Message = message;
        Description = description;
    }

    public void Forbidden(string message)
    {
        Code = 403;
        Succeeded = false;
        Message = message;
        Description = "";
    }

    public string GetErrorMessage()
    {
        return Message + (string.IsNullOrEmpty(Description) ? "" : (" = " + Description));
    }
}

public class ListResponse<T> : StatusResponse
{
    public int? Count { get; set; }
    public int Filtered { get; set; }
    public List<T> List { get; set; }

    public ListResponse()
    {
        List = [];
        BadRequest();
    }
}

public class ObjectResponse<T> : StatusResponse
{
    public T Data { get; set; }

    public ObjectResponse()
    {
        BadRequest();
    }
}
