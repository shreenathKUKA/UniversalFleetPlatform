using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;
using UFP.Modules.Identity.Application.Interfaces;

// using Microsoft.AspNetCore.Identity.Data;
using UFP.Modules.Identity.Contracts.Authentication;

namespace UFP.API.Endpoints.Identity
{
    public static class IdentityEndpoints
    {
        public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder endpoints)
        {
            var group = endpoints.MapGroup("/api/identity")
                .WithTags("Identity");



            // group.MapPost("/register", async (RegisterRequest request, IIdentityService authService) =>
            // {
            //     var result = await authService.RegisterAsync(request);
            //     return Results.Ok(result);
            // });
            // group.MapPost("/register");


            // ----------Login API---------------------------------------------------------------------------------------

            group.MapPost("/login", async Task<IResult> (LoginRequest request, IIdentityService identityService) =>
            {
                var result = await identityService.LoginAsync(request);
                return result.IsAuthenticated
                    ? Results.Ok(result)
                    : Results.Json(result, statusCode: StatusCodes.Status401Unauthorized);
            })
            .WithSummary("Authenticate a user and return an access token.")
            .Produces<LoginResponse>(StatusCodes.Status200OK)
            .Produces<LoginResponse>(StatusCodes.Status401Unauthorized);
            

            // ----------Logout API---------------------------------------------------------------------------------------

        
            group.MapPost("/logout", async (IIdentityService identityService) =>
            {
                await identityService.LogoutAsync();
                return Results.Ok(new
                {
                    Message = "Discard this access token; it remains valid until it expires."
                });
            })
            .WithSummary("Record logout for the authenticated client; the JWT is not revoked.")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();



            // ---------Get Current User Info API---------------------------------------------------------------------------------------
            
            group.MapGet("/me", (HttpContext context) =>
            {
                var user = context.User;
            
                return Results.Ok(new
                {
                    UserId = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                    Email = user.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value,
                    UserName = user.Identity?.Name,
                    Roles = user.FindAll(System.Security.Claims.ClaimTypes.Role)
                                .Select(claim => claim.Value)
                });
            })
            .RequireAuthorization();

            return endpoints;
        }
        
    }
}