using Khazen.Domain.Entities.UsersModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Sanad.Core.Entities;
using Sanad.DAL.Entities;
using System.Reflection.Emit;

namespace Sanad.DAL.Context
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {
        }
        public DbSet<Volunteer> Volunteers { get; set; }
        public DbSet<DeafUser> DeafUsers { get; set; }
        public DbSet<BlacklistedToken> BlacklistedTokens { get; set; }
        public DbSet<Letter> Letters { get; set; }
        public DbSet<Number> Numbers { get; set; }
        public DbSet<Word> Words { get; set; }
        public DbSet<TextToSpeechAudio> TextToSpeechAudios { get; set; }
        public DbSet<Video> Videos { get; set; }
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Medicine> Medicines { get; set; }

        public DbSet<MedicineDay> MedicineDays { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Seed Roles
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole { Name = "Admin", NormalizedName = "ADMIN" },
                new IdentityRole { Name = "Volunteer", NormalizedName = "VOLUNTEER" },
                new IdentityRole { Name = "DeafUser", NormalizedName = "DEAFUSER" }
            );
            builder.Entity<Letter>().HasData(
           new Letter { Id = 1, LetterChar = "أ", ImageUrl = "/images/letters/alef.png" },
           new Letter { Id = 2, LetterChar = "ب", ImageUrl = "/images/letters/baa.png" },
           new Letter { Id = 3, LetterChar = "ت", ImageUrl = "/images/letters/taa.png" },
           new Letter { Id = 4, LetterChar = "ث", ImageUrl = "/images/letters/thaa.png" },
           new Letter { Id = 5, LetterChar = "ج", ImageUrl = "/images/letters/jeem.png" },
           new Letter { Id = 6, LetterChar = "ح", ImageUrl = "/images/letters/haa.png" },
           new Letter { Id = 7, LetterChar = "خ", ImageUrl = "/images/letters/khaa.png" },
           new Letter { Id = 8, LetterChar = "د", ImageUrl = "/images/letters/dal.png" },
           new Letter { Id = 9, LetterChar = "ذ", ImageUrl = "/images/letters/thal.png" },
           new Letter { Id = 10, LetterChar = "ر", ImageUrl = "/images/letters/raa.png" },
           new Letter { Id = 11, LetterChar = "ز", ImageUrl = "/images/letters/zay.png" },
           new Letter { Id = 12, LetterChar = "س", ImageUrl = "/images/letters/seen.png" },
           new Letter { Id = 13, LetterChar = "ش", ImageUrl = "/images/letters/sheen.png" },
           new Letter { Id = 14, LetterChar = "ص", ImageUrl = "/images/letters/saad.png" },
           new Letter { Id = 15, LetterChar = "ض", ImageUrl = "/images/letters/daad.png" },
           new Letter { Id = 16, LetterChar = "ط", ImageUrl = "/images/letters/taa2.png" },
           new Letter { Id = 17, LetterChar = "ظ", ImageUrl = "/images/letters/zaa.png" },
           new Letter { Id = 18, LetterChar = "ع", ImageUrl = "/images/letters/ain.png" },
           new Letter { Id = 19, LetterChar = "غ", ImageUrl = "/images/letters/ghain.png" },
           new Letter { Id = 20, LetterChar = "ف", ImageUrl = "/images/letters/faa.png" },
           new Letter { Id = 21, LetterChar = "ق", ImageUrl = "/images/letters/qaaf.png" },
           new Letter { Id = 22, LetterChar = "ك", ImageUrl = "/images/letters/kaaf.png" },
           new Letter { Id = 23, LetterChar = "ل", ImageUrl = "/images/letters/laam.png" },
           new Letter { Id = 24, LetterChar = "م", ImageUrl = "/images/letters/meem.png" },
           new Letter { Id = 25, LetterChar = "ن", ImageUrl = "/images/letters/noon.png" },
           new Letter { Id = 26, LetterChar = "ه", ImageUrl = "/images/letters/haa2.png" },
           new Letter { Id = 27, LetterChar = "و", ImageUrl = "/images/letters/waw.png" },
           new Letter { Id = 28, LetterChar = "ي", ImageUrl = "/images/letters/yaa.png" }
       );

            // Numbers
            builder.Entity<Number>().HasData(
                new Number { Id = 1, Value = 0, ImageUrl = "/images/numbers/0.jpg" },
                new Number { Id = 2, Value = 1, ImageUrl = "/images/numbers/1.jpg" },
                new Number { Id = 3, Value = 2, ImageUrl = "/images/numbers/2.jpg" },
                new Number { Id = 4, Value = 3, ImageUrl = "/images/numbers/3.jpg" },
                new Number { Id = 5, Value = 4, ImageUrl = "/images/numbers/4.jpg" },
                new Number { Id = 6, Value = 5, ImageUrl = "/images/numbers/5.jpg" },
                new Number { Id = 7, Value = 6, ImageUrl = "/images/numbers/6.jpg" },
                new Number { Id = 8, Value = 7, ImageUrl = "/images/numbers/7.jpg" },
                new Number { Id = 9, Value = 8, ImageUrl = "/images/numbers/8.jpg" },
                new Number { Id = 10, Value = 9, ImageUrl = "/images/numbers/9.jpg" },
                new Number { Id = 11, Value = 10, ImageUrl = "/images/numbers/10.jpg" },
                new Number { Id = 12, Value = 11, ImageUrl = "/images/numbers/11.jpg" },
                new Number { Id = 13, Value = 12, ImageUrl = "/images/numbers/12.jpg" },
                new Number { Id = 14, Value = 13, ImageUrl = "/images/numbers/13.jpg" },
                new Number { Id = 15, Value = 14, ImageUrl = "/images/numbers/14.jpg" },
                new Number { Id = 16, Value = 15, ImageUrl = "/images/numbers/15.jpg" },
                new Number { Id = 17, Value = 16, ImageUrl = "/images/numbers/16.jpg" },
                new Number { Id = 18, Value = 17, ImageUrl = "/images/numbers/17.jpg" },
                new Number { Id = 19, Value = 18, ImageUrl = "/images/numbers/18.jpg" },
                new Number { Id = 20, Value = 19, ImageUrl = "/images/numbers/19.jpg" },
                new Number { Id = 21, Value = 20, ImageUrl = "/images/numbers/20.jpg" },
                new Number { Id = 22, Value = 21, ImageUrl = "/images/numbers/21.jpg" }
            );
            //Words
            builder.Entity<Word>().HasData(
                new Word { Id = 1, WordText = "جميل", ImageUrl = "/images/Words/beautiful.jpg" },
                new Word { Id = 2, WordText = "حب", ImageUrl = "/images/Words/love.jpg" },
                new Word { Id = 3, WordText = "سلام", ImageUrl = "/images/Words/peace.jpg" },
                new Word { Id = 4, WordText = "يبكي", ImageUrl = "/images/Words/cry.jpg" },
                new Word { Id = 5, WordText = "بيت", ImageUrl = "/images/Words/home.jpg" },
                new Word { Id = 6, WordText = "أحبك", ImageUrl = "/images/Words/i_love_you.jpg" },
                new Word { Id = 7, WordText = "شمال", ImageUrl = "/images/Words/left.jpg" },
                new Word { Id = 8, WordText = "يسمع", ImageUrl = "/images/Words/hear.jpg" },
                new Word { Id = 9, WordText = "يسكت", ImageUrl = "/images/Words/silent.jpg" },
                new Word { Id = 10, WordText = "نعم", ImageUrl = "/images/Words/yes.jpg" },
                new Word { Id = 11, WordText = "لا", ImageUrl = "/images/Words/no.jpg" },
                new Word { Id = 12, WordText = "ينام", ImageUrl = "/images/Words/sleep.jpg" },
                new Word { Id = 13, WordText = "شكرا", ImageUrl = "/images/Words/thanks.jpg" },
                new Word { Id = 14, WordText = "طويل", ImageUrl = "/images/Words/tall.jpg" },
                new Word { Id = 15, WordText = "شجاع", ImageUrl = "/images/Words/brave.jpg" },
                new Word { Id = 16, WordText = "صديق", ImageUrl = "/images/Words/friend.jpg" },
                new Word { Id = 17, WordText = "قصير", ImageUrl = "/images/Words/short.jpg" },
                new Word { Id = 18, WordText = "يمين", ImageUrl = "/images/Words/right.jpg" },
                new Word { Id = 19, WordText = "أنا", ImageUrl = "/images/Words/me.jpg" },
                new Word { Id = 20, WordText = "أنت/أنتي", ImageUrl = "/images/Words/you.jpg" }
            );
            //Videos 
            builder.Entity<Video>().HasData(

               new Video
               {
                   Id = 1,
                   Title = "كورس لغة الإشارة للمبتدئين",
                   VideoUrl = "https://youtube.com/playlist?list=PLaQzmDaYayMCuW3Y0LhKnYON8u5_QQYsW&si=8Wy1cUqxDLxxuzzQ",
                   ThumbnailUrl = "/VideosImages/Sign language course for beginners.PNG"

               },

               new Video
               {
                   Id = 2,
                   Title = "المستوى الثاني) كون جملة بلغة الإشارة)",
                   VideoUrl = "https://youtube.com/playlist?list=PLaQzmDaYayMBvUuIGcNvgAQqK8ok_JRdB&si=NdSwVbyXBmEjlZUP",
                   ThumbnailUrl = "/VideosImages/(Level 2) Construct a sentence in sign language.PNG"

               },

               new Video
               {
                   Id = 3,
                   Title = "كلمات التعارف كاملة بلغة الاشارة",
                   VideoUrl = "https://youtu.be/CULmNXeWxIA?si=0qLgNS_FscULEwXl",
                   ThumbnailUrl = "/VideosImages/Complete introductions in sign language.PNG"
               },

               new Video
               {
                   Id = 4,
                   Title = "تعلم اشارات الحيوانات بلغة الاشاره",
                   VideoUrl = "https://youtu.be/bN8SXRZIQr4?si=NAECe5nZGDwEW0vA",
                   ThumbnailUrl = "/VideosImages/Learn animal signs in sign language.PNG"
               },
               new Video
               {
                   Id = 5,
                   Title = "اشارات وسائل المواصلات",
                   VideoUrl = "https://youtu.be/vwc1X2SEhJ0?si=KSdaSnnLkjQv3sUE",
                   ThumbnailUrl = "/VideosImages/Transportation signals.PNG"
               },
               new Video
               {
                   Id = 6,
                   Title = "اشارات الملابس بلغة الاشاره",
                   VideoUrl = "https://youtu.be/CcC4VuuGn40?si=TmOGpeeFSnlxJWbb",
                   ThumbnailUrl = "/VideosImages/Clothing signs in sign language.PNG"
               },
               new Video
               {
                   Id = 7,
                   Title = "اشارات المشروبات بلغة الاشاره للأطفال",
                   VideoUrl = "https://youtu.be/9ZZKwXxWADA?si=062EI6-51Zg4GL3b",
                   ThumbnailUrl = "/VideosImages/Drink signs in sign language for children.PNG"
               },
               new Video
               {
                   Id = 8,
                   Title = "اشارات المدرسة والجامعات بلغة الاشاره",
                   VideoUrl = "https://youtu.be/NNDdLxms4-4?si=vprHmbQtmwye1xpY",
                   ThumbnailUrl = "/VideosImages/School and university signs in sign language.PNG"
               },
               new Video
               {
                   Id = 9,
                   Title = "اشارات الطعام بلغة الاشاره",
                   VideoUrl = "https://youtu.be/8-jtg7yALiE?si=Ys_ak9bvsARyMrvt",
                   ThumbnailUrl = "/VideosImages/Food signs in sign language.PNG"
               },
               new Video
               {
                   Id = 10,
                   Title = "اشارات الشارع بلغة الاشاره",
                   VideoUrl = "https://youtu.be/_IT2huU2B-8?si=RXeD0lFPj98YwuGB",
                   ThumbnailUrl = "/VideosImages/Street signs in sign language.PNG"
               }
           );
        }
    }
}
