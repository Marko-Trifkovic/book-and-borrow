namespace BookBorrow.Model.Exceptions;

// Poruka ide direktno korisniku, zato mora biti jasna i bez tehničkih detalja.
public class BusinessException(string message) : Exception(message);

public class NotFoundException(string message) : Exception(message);
