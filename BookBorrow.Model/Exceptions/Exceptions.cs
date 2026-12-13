namespace BookBorrow.Model.Exceptions;

public class BusinessException(string message) : Exception(message);

public class NotFoundException(string message) : Exception(message);
