using AutoMapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UdemyNLayerProject.WinFormUI
{
   public partial class Form1 : Form
   {
      private readonly IMapper _mapper;
      private readonly CategoryApiService _categoryApiService;
      HttpClient client = new HttpClient();
      
      public Form1()
      {
         InitializeComponent();
         client.BaseAddress = new Uri("http://localhost:34511/api/");
      }

    
      private async void button2_Click(object sender, EventArgs e)
      {
         await GetAll();
      }

      public async Task<CategoryDto> GetByIdAsync()
      {
         var response = await client.GetAsync(txtUri.Text + @"/" + txtId.Text);
         if (response.IsSuccessStatusCode)
         {
            return JsonConvert.DeserializeObject<CategoryDto>(await response.Content.ReadAsStringAsync());
         }
         else
         {
            return null;
         }
      }

      async Task GetAll()
      {
         txtResponse.Clear();
         IEnumerable<CategoryDto> categoryDtos;
         HttpResponseMessage response = await client.GetAsync(txtUri.Text);
         categoryDtos = JsonConvert.DeserializeObject<IEnumerable<CategoryDto>>(await response.Content.ReadAsStringAsync());
         foreach (var item in categoryDtos)
         {
            txtResponse.Text += item.Name + Environment.NewLine;
         }         
      }
      async Task Delete()
      {
         var response = await client.DeleteAsync(txtUri.Text + @"/" + txtId.Text);
      }
      async Task<bool> Update(CategoryDto categoryDto)
      {
         var stringContent = new StringContent(JsonConvert.SerializeObject(categoryDto), Encoding.UTF8, "application/json");

         var response = await client.PutAsync("categories", stringContent);
         if (response.IsSuccessStatusCode)
         {
            return true;
         }
         else
         {
            return false;
         }
      }
      public async Task<CategoryDto> AddAsync(CategoryDto categoryDto)
      {
         var stringContent = new StringContent(JsonConvert.SerializeObject(categoryDto), Encoding.UTF8, "application/json");

         var response = await client.PostAsync("categories", stringContent);

         if (response.IsSuccessStatusCode)
         {
            categoryDto = JsonConvert.DeserializeObject<CategoryDto>(await response.Content.ReadAsStringAsync());

            return categoryDto;
         }
         else
         {
            return null;
         }
      }     
      private async void btnGetById_Click(object sender, EventArgs e)
      {
         CategoryDto category = await GetByIdAsync();
         txtResponse.Text = category.Name;
      }
      private async void btnDelete_Click(object sender, EventArgs e)
      {
         await Delete();
      }
      private async void btnGetAll_Click(object sender, EventArgs e)
      {
         //Bu sadece Categoryde Düzgün çalışır çünki Categorynin satdece DTo su hazır
         txtUri.Text = "Categories";
          await GetAll();
      }

      private async void btnOku_Click(object sender, EventArgs e)
      {
         await JsonResponse();
      }

      async Task JsonResponse() //Youtube
      {
         HttpResponseMessage response = await client.GetAsync(txtUri.Text);
         txtResponse.Text = await response.Content.ReadAsStringAsync();
      }

      private async void btnAdd_Click(object sender, EventArgs e)
      {
         CategoryDto category = new CategoryDto();
         category.Name = txtName.Text;
         await AddAsync(category);
      }

      private async void btnUpdate_Click(object sender, EventArgs e)
      {
         var category = await GetByIdAsync();
         category.Name = txtName.Text;


         bool cevap = await Update(category);

         if (cevap)
         {
            MessageBox.Show("Kayıt Başarılı");
         }
         else
         {
            MessageBox.Show("Kayıt Başarısız");
         }
      }

      
   }
}
