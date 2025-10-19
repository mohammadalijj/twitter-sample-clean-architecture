using Domain.Shared;

namespace Domain.Errors;

public static class DomainErrors
{
	public static class Article
	{
		public static readonly Error NotFound = new(
			"Article.NotFound",
			"Article Not Found");
	}
	public static class FCMAdminToken
	{
		public static readonly Error NotFound = new(
			"Token.NotFound",
			"Token Not Found");
	}
	public static class Professions
	{
		public static readonly Error NotFound = new(
			"Professions.NotFound",
			"Professions Not Found");
	}

	public static class BookingSchedule
	{
		public static readonly Error NotFound = new(
			"BookingSchedule.NotFound",
			"Booking Schedule Not Found");
	}

	public static class Account
	{
		public static readonly Error NotFound = new(
			"Account.NotFound",
			"Account Not Found");
	}

	public static class Comment
	{
		public static readonly Error NotFound = new(
			"Comment.NotFound",
			"Comment Not Found");
	}

	public static class BookingHistory
	{
		public static readonly Error NotFound = new(
			"BookingHistory.NotFound",
			"Booking History Not Found");
		public static readonly Error ClosedOnSunday = new(
			"Booking.ClosedOnSunday",
			"We Are Closed On Sunday");
		public static readonly Error BookAlreadyTaken = new(
			"BookingHistory.BookAlreadyTaken",
			"The specified book is already taken");
	}

	public static class User
	{
		public static readonly Error EmailAlreadyInUse = new(
			"User.EmailAlreadyInUse",
			"The specified email is already in use");

		public static readonly Error NotFound = new(
			"User.NotFound",
			"User Not Found");
		public static readonly Error WrongPassword = new(
			"User.PasswordWrong",
			"The Password Is Wrong");

		public static readonly Error ChangePasswordTokenExpired = new(
			"password token has expired",
			"password token has expired");

		public static readonly Error ConfirmForgetPasswordFailed = new(
			"confirm forget password failed",
			"confirm forget password failed");

		public static readonly Error RefreshTokenInvalid = new(
			"refresh token is invalid",
			"refresh token is invalid");

		public static readonly Error UserEmailNotVerified = new(
			"email of user is not verified",
			"email of user is not verified");


	}


	public static class Email
	{
		public static readonly Error Empty = new(
			"Email.Empty",
			"Email is empty");

		public static readonly Error InvalidFormat = new(
			"Email.InvalidFormat",
			"Email format is invalid");

		public static readonly Error UsedBefore = new(
			"Email.UsedBefore",
			"Email used before");

		public static readonly Error EmailTokenExpired = new(
			"Email.TokenExpired",
			"Email token expired");

		public static readonly Error ConfirmationFailed = new(
			"Email.ConfirmationFailed",
			"Email Confirmation Failed");
	}

	public static class Password
	{

		public static readonly Error InvalidFormat = new(
			"Password.InvalidFormat",
			"Password format is invalid");

		public static readonly Error ChangePasswordFailed = new(
			"Password.OldPasswordWrong",
			"Old Password is wrong");

		public static readonly Error Empty = new(
			"Password.Empty",
			"Password is empty");

	}

	public static class Username
	{

		public static readonly Error InvalidFormat = new(
			"Password.InvalidFormat",
			"Password format is invalid");

		public static readonly Error UsernameUsedBefore = new(
			"Username.UsedBefore",
			"Username used before");

	}

	//todo : check it again
	public static class Title
	{
		public static readonly Error Empty = new(
			"Title.Empty",
			"Title is empty");
		//todo : ask ali for the length of title
		public static readonly Error TooLong = new(
			"LastName.TooLong",
			"Title name is too long");

		public static readonly Error InvalidFormat = new(
			"Title.InvalidFormat",
			"Title invalid format");
	}

	//public static class LastName
	//{
	//    public static readonly Error Empty = new(
	//        "LastName.Empty",
	//        "Last name is empty");

	//    public static readonly Error TooLong = new(
	//        "LastName.TooLong",
	//        "Last name is too long");
	//}
}
