using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using UFP.Modules.Identity.Application.Interfaces;

namespace UFP.Modules.Identity.Infrastructure.Authentication
{
    public sealed class CurrentUserService : ICurrentUserService  //From Interface
    {
        
        private readonly IHttpContextAccessor _httpContextAccessor; //Variable 


    
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)  // Constructor
        {
            _httpContextAccessor = httpContextAccessor;
        }


         //Interface Property 1
        public Guid? UserId  
        {
            get
            {
                var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier); //
                return Guid.TryParse(userIdClaim, out var id) ? id : null;
            }
        }



        //Interface Property 2
        public string? Email => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);  
    }
}