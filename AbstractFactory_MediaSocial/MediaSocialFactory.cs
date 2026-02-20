using AbstractFactory_MediaSocial.Products;

namespace AbstractFactory_MediaSocial
{
    public class MediaSocialFactory : AbstractFactory
    {
        public override MediaSocial CreateMediaSocial()
        {
            //return new MediaSocialTwitter();
            return new MediaSocialFacebook();
        }
    }
}
