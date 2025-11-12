

 
using ErrorOr;
using Resume.Shared.Abstractions.Interfaces.Bus;

namespace Resume.Infrastructure.Dispatcher.Errors;

public static partial class BusErrors 
{
    public static class Command
    {
        public static Error ICommandHandlerIsNull => Error.Unexpected(
            code: "ICommandHandler.Null",
            description: "ICommandHandler Is Null");

        public static Error IValidationCommandHandlerIsFalse(ICommand command) => Error.Unexpected(
           code: "IValidationCommandHandler.False",
           description: "" + command.GetType().ToString() + " Validation Is False");
        public static Error IUserorizeCommandHandlerDeny(ICommand command) => Error.Unexpected(
         code: "IUserorizeCommandHandler.Deny",
         description: "" + command.GetType().ToString() + " Userorize Is Deny");

    }

    public static class Query
    {
        public static Error IQueryHandlerIsNull => Error.Unexpected(
            code: "IQueryHandler.Null",
            description: "IQueryHandler Is Null");

        public static Error IValidationQueryHandlerIsFalse(IQuery query) => Error.Unexpected(
           code: "IValidationQueryHandler.False",
           description: "" + query.GetType().ToString() + " Validation Is False");
        public static Error IUserorizeQueryHandlerDeny(IQuery query) => Error.Unexpected(
         code: "IUserorizeQueryHandler.Deny",
         description: "" + query.GetType().ToString() + " Userorize Is Deny");

    }
}
