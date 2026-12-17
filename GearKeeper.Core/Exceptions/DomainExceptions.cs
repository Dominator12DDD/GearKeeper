namespace GearKeeper.Core.Exceptions;

/// <summary>The request is well-formed but breaks a business rule. Maps to HTTP 400.</summary>
public sealed class InvalidRequestException(string message) : Exception(message);

/// <summary>A resource the request refers to does not exist. Maps to HTTP 404.</summary>
public sealed class ResourceNotFoundException(string message) : Exception(message);

/// <summary>The request conflicts with the current state of a resource. Maps to HTTP 409.</summary>
public sealed class ResourceConflictException(string message) : Exception(message);
