using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using UFP.Modules.Identity.Application.Interfaces;

// using Microsoft.AspNetCore.Identity.Data;
using UFP.Modules.Identity.Contracts.Authentication;

namespace UFP.API.Endpoints.Identity
{
    public static class IdentityEndpoints
    {
        public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder endpoints)
        {
            var group = endpoints.MapGroup("/api/identity").WithTags("Identity");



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
            .Produces<LoginResponse>(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status500InternalServerError);



            // ----------Logout API---------------------------------------------------------------------------------------


            group.MapPost("/logout", async (IIdentityService identityService) =>
            {
                await identityService.LogoutAsync();
                return Results.Ok(new
                {
                    Message = "Logout successful. Access token revoked."
                });
            })
            .WithSummary("Record logout for the authenticated client; the JWT is not revoked.")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .RequireAuthorization(new AuthorizeAttribute
            {
                AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme
            });



            // ---------Get Current User Info API---------------------------------------------------------------------------------------

            group.MapGet("/me",
            async (IIdentityService identityService) =>
            {
                var currentUser = await identityService.GetCurrentUserAsync();
                return currentUser is null ? Results.Unauthorized() : Results.Ok(currentUser);
            })
                .WithSummary("Returns information about the currently authenticated user.")
                .Produces<CurrentUserResponse>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status401Unauthorized)
                .RequireAuthorization(new AuthorizeAttribute
                {
                    AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme
                });

            


            group.MapPost(
                "/refresh",
                async ( RefreshTokenRequest request, IIdentityService identityService) =>
                {
                    var result = await identityService.RefreshTokenAsync(request);
            
                    return result is null
                        ? Results.Unauthorized()
                        : Results.Ok(result);
                });


                return endpoints;

        }

    }
}