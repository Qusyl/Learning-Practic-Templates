using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interface
{
    public interface ITokenService
    {
        public string GenerateToken(User user);
        
    }
}
