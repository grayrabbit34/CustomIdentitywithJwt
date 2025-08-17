using System;
using System.ComponentModel.DataAnnotations;


//model validation aşağıdaki kodlar

namespace CustomIdentitywithJwt.Models
{
	public class RegisterRequest
	{
		[EmailAddress]
		[Required(ErrorMessage ="Email girilmesi zorunludur")]
		[MaxLength(50)]
		[MinLength(15)]
		public string Email { get; set; }


        [Required]
        [MinLength(5)]
        public string Password { get; set; }

		[Compare(nameof(Password))]
		public string ConfirmPassword { get; set; }

	
	}
}

