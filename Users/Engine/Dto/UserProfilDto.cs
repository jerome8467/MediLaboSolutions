namespace Users.Engine.Dto
{
    /// <summary>
    /// Profile of the logged-in user returned to the Front, with its JWT token.
    /// </summary>
    public class UserProfilDto
    {
        public string UserName {get; set;} = null!;
        public string FirstName {get; set;} = null!;
        public string LastName { get; set; } = null!;
        public string Role { get; set; } = null!;
        public string Token { get; set; } = null!;
    }
}
