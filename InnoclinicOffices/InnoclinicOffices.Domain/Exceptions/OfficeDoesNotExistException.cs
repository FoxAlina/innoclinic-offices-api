namespace InnoclinicOffices.Domain.Exceptions;

public class OfficeDoesNotExistException : Exception
{
    public OfficeDoesNotExistException():base("Office does not exist.") { }
}
