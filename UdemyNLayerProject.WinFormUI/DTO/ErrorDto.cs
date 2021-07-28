using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UdemyNLayerProject.WinFormUI
{
   public class ErrorDto
   {

      public ErrorDto()
      {
         Errors = new List<string>();
      }
      public List<String> Errors { get; set; }
      public int Status { get; set; }
   }
}
