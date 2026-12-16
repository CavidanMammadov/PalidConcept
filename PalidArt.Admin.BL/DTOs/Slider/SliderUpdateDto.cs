using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalidArt.Admin.BL.DTOs.Slider
{
    public class SliderUpdateDto
    {
        public string Title  { get; set; }
        public string Subtitle { get; set; }
        public IFormFile? Image { get; set; }
    }
}
