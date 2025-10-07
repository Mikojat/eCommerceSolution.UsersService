using eCommerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Core.RepositoryContracts;

public interface IUserRepositoty
{
    /// <summary>
    /// Method to add user to the data store and return the added user
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>

    Task<ApplicationUser?> AddUser(ApplicationUser user);

    /// <summary>
    /// Method to retrive existing user
    /// </summary>
    /// <param name="email"></param>
    /// <param name="password"></param>
    /// <returns></returns>
    Task<ApplicationUser?> GetUserByEmailAndPassword(string? email, string? password);
}
