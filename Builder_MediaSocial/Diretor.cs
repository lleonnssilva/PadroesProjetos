using Builder_MediaSocial.Build;

namespace Builder_MediaSocial
{
    public class Director
    {
        public Director(MediaSocialBuilder builder)
        {
            builder.Post();
            builder.Like();
        }
    }
}
