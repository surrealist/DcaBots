namespace DcaBots.Apis.Controllers;

using DcaBots.Apis.DTOs;
using DcaBots.Services;

public static class UsersController
{
    public static void MapUsersEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/users").WithTags("Users");

        // POST /api/users - Create a new user
        group.MapPost("/", CreateUser)
            .Produces<CreateUserResponse>(StatusCodes.Status201Created)
            .WithTags("Users");

        group.MapPost("/{userId}/bots", CreateBot)
            .Produces<CreateBotResponse>(StatusCodes.Status201Created)
            .WithTags("Users");
    }

    private static async Task<IResult> CreateUser(CreateUserRequest request, UserService userService)
    {
        // Delegate business logic to the service layer
        var newUser = await userService.CreateUserAsync(request.Name);

        // Map to response DTO
        var response = new CreateUserResponse
        {
            UserId = newUser.UserId,
            Name = newUser.Name,
        };

        return Results.Created($"/api/users/{newUser.UserId}", response);
    }

    private static async Task<IResult> CreateBot(CreateBotRequest request, 
        UserService userService,
        Guid userId)
    {
        // Delegate business logic to the service layer
        var newBot = await userService.CreateBotAsync(userId, request.Name, request.Symbol, request.Amount, request.Time);

        // Map to response DTO
        var response = new CreateBotResponse
        {
            BotId = newBot.BotId,
            Name = newBot.Name,
            Symbol = newBot.Symbol,
            Amount = newBot.Amount,
        };

        return Results.Created($"/api/users/{userId}/bots/{newBot.BotId}", response);
    }
}
