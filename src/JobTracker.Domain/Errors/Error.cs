using System;
using System.Collections.Generic;
using System.Text;

namespace JobTracker.Domain.Errors
{
    public sealed record Error(string Code, string Message)
    {
        public static readonly Error None = new(string.Empty, string.Empty);

        // General
        public static Error NotFound(string entity, Guid id) =>
            new($"{entity}.NotFound", $"{entity} with ID '{id}' was not found.");

        public static Error NullValue(string field) =>
        new("General.NullValue", $"'{field}' cannot be null or empty.");
    }
}
