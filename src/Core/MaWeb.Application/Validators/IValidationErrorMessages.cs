
namespace MaWeb.Application.Validators
{

    // ---- Customizable based on the project ----

    public interface IValidationErrorMessages
    {
        // - - - - Reqired - - - - - - - 
        string RequiredTitle { get; }
        string RequiredDescription { get; }
        string RequiredIntroduction { get; }
        string RequiredSlug { get; }
        string RequiredUrl { get; }
        string RequiredCategoryType { get; }
        string RequiredPosterName { get; }
        string RequiredOwnerType { get; }
        string RequiredPhoneNumber { get; }
        string RequiredCity { get; }
        string RequiredRegion { get; }
        string RequiredAddress { get; }
        string RequiredPostalCode { get; }


        // - - - - Invalid - - - - - - -
        string InvalidId { get; }
        string InvalidText { get; }
        string InvalidOwnerId { get; }
        string InvalidSlug { get; }
        string InvalidUrl { get; }
        string InvalidPosterName { get; }
        string InvalidPosNumber { get; }
        string InvalidParentId { get; }
        string InvalidPhoneNumber { get; }
        string InvalidPrice { get; }
        string InvalidDiscount { get; }


        // - - - - Other - - - - - - -
        string TitleMaxLengthExceeded(int maxLength);
        string DescriptionMaxLengthExceeded(int maxLength);
        string IntroductionMaxLengthExceeded(int maxLength);
        string SlugMaxLengthExceeded(int maxLength);
        string UrlMaxLengthExceeded(int maxLength);
        string DiscountMustLessThanPrice { get; }
    }

    #region Persian validation error messages

    public class PersianValidationErrorMessages : IValidationErrorMessages
    {
        // - - - - Reqired - - - - - - - 
        public string RequiredTitle { get; } = "لطفا عنوان را وارد کنید";
        public string RequiredDescription { get; } = "لطفا توضیحات را وارد کنید";
        public string RequiredIntroduction { get; } = "لطفا مقدمه را وارد کنید";
        public string RequiredSlug { get; } = "لطفا نامک را وارد کنید";
        public string RequiredUrl { get; } = "لطفا url را وارد کنید";
        public string RequiredCategoryType { get; } = "نوع دسته بندی را وارد کنید";
        public string RequiredPosterName { get; } = "نام پوستر را وارد کنید";
        public string RequiredOwnerType { get; } = "نوع مالکیت را مشخص کنید";
        public string RequiredPhoneNumber { get; } = "لطفا شماره تماس را وارد کنید";
        public string RequiredCity { get; } = "لطفا شهر را وارد کنید";
        public string RequiredRegion { get; } = "لطفا استان را وارد کنید";
        public string RequiredAddress { get; } = "لطفا آدرس را وارد کنید";
        public string RequiredPostalCode { get; } = "لطفا کد پستی را وارد کنید";


        // - - - - Invalid - - - - - - -
        public string InvalidId { get; } = "شناسه وارد شده معتبر نیست";
        public string InvalidText { get; } = "از کاراکتر مجاز استفاده کنید";
        public string InvalidOwnerId { get; } = "شناسه صاحب اثر معتبر نیست";
        public string InvalidSlug { get; } = "لطفا از کاراکتر مجاز ( حروف کوچک اینگلیسی بدون فاصله ) استفاده کنید";
        public string InvalidUrl { get; } = "لطفا از url معتبر استفاده کنید";
        public string InvalidPosterName { get; } = "برای نام پوستر ، از کاراکتر مجاز استفاده کنید";
        public string InvalidPosNumber { get; } = "از اعداد صحیح مثبت استفاده کنید";
        public string InvalidParentId { get; } = "شناسه ی والد معتبر نیست";
        public string InvalidPhoneNumber { get; } = "شماره تماس معتبر نیست";
        public string InvalidPrice { get; } = "فرمت قیمت وارد شده صحیح نیست";
        public string InvalidDiscount { get; } = "فرمت قیمت تخفیفی وارد شده صحیح نیست";


        // - - - - Other - - - - - - -

        public string TitleMaxLengthExceeded(int maxLength)
        {
            return $"جهت سئوی بهتر از عنوان کمتر از {maxLength} کاراکتر استفاده کنید";
        }

        public string DescriptionMaxLengthExceeded(int maxLength)
        {
            return $"جهت سئوی بهتر از توضیحات کمتر از {maxLength} کاراکتر استفاده کنید";
        }

        public string IntroductionMaxLengthExceeded(int maxLength)
        {
            return $"جهت سئوی بهتر از مقدمه کمتر از {maxLength} کاراکتر استفاده کنید";
        }

        public string SlugMaxLengthExceeded(int maxLength)
        {
            return $"جهت سئوی بهتر از نامک کمتر از {maxLength} کاراکتر استفاده کنید";
        }

        public string UrlMaxLengthExceeded(int maxLength)
        {
            return $"جهت سئوی بهتر از url کمتر از {maxLength} کاراکتر استفاده کنید";
        }

        public string DiscountMustLessThanPrice { get; } = "قیمت تخفیفی باید کمتر از قیمت اصلی باشذ";
    }

    #endregion

    #region English validation error messages

    public class EnglishValidationErrorMessages : IValidationErrorMessages
    {
        // - - - - Reqired - - - - - - - 
        public string RequiredTitle { get; } = "Please enter a title";
        public string RequiredDescription { get; } = "Please enter a description";
        public string RequiredIntroduction { get; } = "Please enter an introduction";
        public string RequiredSlug { get; } = "Please enter a slug";
        public string RequiredUrl { get; } = "Please enter a Url";
        public string RequiredCategoryType { get; } = "Please enter the category type";
        public string RequiredPosterName { get; } = "Please enter the poster name";
        public string RequiredOwnerType { get; } = "Please specify the ownership type";
        public string RequiredPhoneNumber { get; } = "Please enter the phone number";
        public string RequiredCity { get; } = "Please enter the city";
        public string RequiredRegion { get; } = "Please enter the region";
        public string RequiredAddress { get; } = "Please enter an address";
        public string RequiredPostalCode { get; } = "Please enter a postal code";


        // - - - - Invalid - - - - - - - 
        public string InvalidId { get; } = "Please use valid Id";
        public string InvalidText { get; } = "Please use valid characters";
        public string InvalidOwnerId { get; } = "The owner ID is not valid";
        public string InvalidSlug { get; } = "Please use valid characters ( lowercase English letters without spaces )";
        public string InvalidUrl { get; } = "Please use valid Url";
        public string InvalidPosterName { get; } = "Use valid characters for the poster name";
        public string InvalidPosNumber { get; } = "Use positive whole numbers";
        public string InvalidParentId { get; } = "The parent ID is not valid";
        public string InvalidPhoneNumber { get; } = "The phone number is not valid";
        public string InvalidPrice { get; } = "The price format is not valid";
        public string InvalidDiscount { get; } = "The discount format is not valid";


        // - - - - Other - - - - - - - 

        public string TitleMaxLengthExceeded(int maxLength)
        {
            return $"For better SEO, use less than {maxLength} characters for the title";
        }

        public string DescriptionMaxLengthExceeded(int maxLength)
        {
            return $"For better SEO, use less than {maxLength} characters for the description";
        }

        public string IntroductionMaxLengthExceeded(int maxLength)
        {
            return $"For better SEO, Use less than {maxLength} characters for the introduction";
        }

        public string SlugMaxLengthExceeded(int maxLength)
        {
            return $"For better SEO, use less than {maxLength} characters for the slug";
        }

        public string UrlMaxLengthExceeded(int maxLength)
        {
            return $"For better SEO, use less than {maxLength} characters for the Url";
        }

        public string DiscountMustLessThanPrice { get; } = "The discount must less than price";
    }

    #endregion

}
