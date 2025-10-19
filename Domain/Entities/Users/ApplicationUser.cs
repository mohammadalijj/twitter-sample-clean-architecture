using Domain.Primitives;
using Domain.ValueObjects;
using Microsoft.AspNetCore.Identity;

namespace Domain.Entities.Users;

//ino migirim mabnaye karbar
public class ApplicationUser : IdentityUser
{
    public ApplicationUser(Email email,
        string userName,
        string passwordHash)
    {
        this.Email = email;
        this.UserName = userName;
        this.PasswordHash = passwordHash;
        this.RegistredAt = DateTime.UtcNow;
        
        base.Email = email.Value;
        base.UserName = UserName;
    }
    //todo : aya baraye username ham value object mikhaym ?
        //bezarim validate esh ham mitonim bokonim
    //todo : aya baraye password ham value object mikhaym ?
    public DateTime RegistredAt { get; private set; }
    public Email Email{ get; private set; }
    public string token { get; private set; }
    public virtual ICollection<ApplicationUserRole> ApplicationUserRoles { get; set; }
    
    public DateTime UpdatedAt { get; private set; }
    
    public DateTime? EmailConfirmTokenAt { get; private set; }
    
    public DateTime? ChangePasswordExpired { get; private set; }
    //public string ChangePasswordToken { get; private set; }
    //public string EmailConfirmToken { get; private set; }

    public static ApplicationUser Create(Email email,
        string username,
        string password)
    {
        return new ApplicationUser(email, username, password);
    }

    //todo : refactor
    public void UpdateEmail(Email email)
    {
        if (!email.Value.Equals(this.Email))
        {
            this.EmailConfirmed = false;
        }
        this.Email = email;
        this.UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateEmailConfirm()
    {
        this.EmailConfirmed = true;
        this.UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePass()
    {
        //this.PasswordHash = password.Value;
        this.UpdatedAt = DateTime.UtcNow;
        this.ChangePasswordExpired = null;
    }

    public void UpdateEmailConfirmationAt()
    {
        //this.EmailConfirmToken = token;
        this.EmailConfirmTokenAt = DateTime.UtcNow;
        this.UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateChangePasswordAt(string token)
    {
        //this.ChangePasswordToken = token;
        this.UpdatedAt = DateTime.UtcNow;

        this.ChangePasswordExpired = DateTime.UtcNow.AddMinutes(5);
    }

    public void UpdateToken(string token)
    {
        this.token = token;
        this.UpdatedAt = DateTime.UtcNow;

    }
}

public class ApplicationRole : IdentityRole
{

    public ApplicationRole()
    {
    }

    public ApplicationRole(string roleName) : base(roleName)
    {
    }
}

public class ApplicationUserRole : IdentityUserRole<string>
{

}


// Custom UserClaim
public class ApplicationUserClaim : IdentityUserClaim<string>
{
    // اضافه کردن فیلدهای دلخواه (اختیاری)
    // public string CustomField { get; set; }
}

// Custom UserLogin
public class ApplicationUserLogin : IdentityUserLogin<string>
{
    // اضافه کردن فیلدهای دلخواه (اختیاری)
}

// Custom RoleClaim
public class ApplicationRoleClaim : IdentityRoleClaim<string>
{
    // اضافه کردن فیلدهای دلخواه (اختیاری)
}

// Custom UserToken
public class ApplicationUserToken : IdentityUserToken<string>
{
    // اضافه کردن فیلدهای دلخواه (اختیاری)
}