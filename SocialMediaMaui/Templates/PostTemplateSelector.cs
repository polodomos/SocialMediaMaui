using SocialMediaMaui.Models;
using SocialMediaMaui.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMediaMaui.Templates;
public class PostTemplateSelector : DataTemplateSelector
{
    public DataTemplate WithImage { get; set; }
    public DataTemplate WithNoImage { get; set; }
    public DataTemplate ImageOnly { get; set; }
    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        if (item is PostModel post)
        {
            if (string.IsNullOrWhiteSpace(post.PhotoUrl))
            {
                // We have only text content
                return WithNoImage;
            }
            if (string.IsNullOrWhiteSpace(post.Content))
            {
                // We have only Photo/image
                return ImageOnly;
            }
            // We have both
            return WithImage;
        }
        return null;
    }
}
