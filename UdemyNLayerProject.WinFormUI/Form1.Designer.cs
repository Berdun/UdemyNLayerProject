
namespace UdemyNLayerProject.WinFormUI
{
   partial class Form1
   {
      /// <summary>
      /// Required designer variable.
      /// </summary>
      private System.ComponentModel.IContainer components = null;

      /// <summary>
      /// Clean up any resources being used.
      /// </summary>
      /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
      protected override void Dispose(bool disposing)
      {
         if (disposing && (components != null))
         {
            components.Dispose();
         }
         base.Dispose(disposing);
      }

      #region Windows Form Designer generated code

      /// <summary>
      /// Required method for Designer support - do not modify
      /// the contents of this method with the code editor.
      /// </summary>
      private void InitializeComponent()
      {
         this.btnOku = new System.Windows.Forms.Button();
         this.txtResponse = new System.Windows.Forms.TextBox();
         this.txtUri = new System.Windows.Forms.TextBox();
         this.btnGetAll = new System.Windows.Forms.Button();
         this.btnGetById = new System.Windows.Forms.Button();
         this.btnAdd = new System.Windows.Forms.Button();
         this.btnDelete = new System.Windows.Forms.Button();
         this.btnUpdate = new System.Windows.Forms.Button();
         this.txtName = new System.Windows.Forms.TextBox();
         this.txtId = new System.Windows.Forms.TextBox();
         this.SuspendLayout();
         // 
         // btnOku
         // 
         this.btnOku.Location = new System.Drawing.Point(713, 10);
         this.btnOku.Name = "btnOku";
         this.btnOku.Size = new System.Drawing.Size(75, 23);
         this.btnOku.TabIndex = 0;
         this.btnOku.Text = "OKU";
         this.btnOku.UseVisualStyleBackColor = true;
         this.btnOku.Click += new System.EventHandler(this.btnOku_Click);
         // 
         // txtResponse
         // 
         this.txtResponse.Location = new System.Drawing.Point(26, 94);
         this.txtResponse.Multiline = true;
         this.txtResponse.Name = "txtResponse";
         this.txtResponse.Size = new System.Drawing.Size(762, 344);
         this.txtResponse.TabIndex = 1;
         this.txtResponse.Text = "txtResponse";
         // 
         // txtUri
         // 
         this.txtUri.Location = new System.Drawing.Point(26, 12);
         this.txtUri.Name = "txtUri";
         this.txtUri.Size = new System.Drawing.Size(681, 20);
         this.txtUri.TabIndex = 2;
         this.txtUri.Text = "Categories";
         // 
         // btnGetAll
         // 
         this.btnGetAll.Location = new System.Drawing.Point(450, 38);
         this.btnGetAll.Name = "btnGetAll";
         this.btnGetAll.Size = new System.Drawing.Size(100, 23);
         this.btnGetAll.TabIndex = 3;
         this.btnGetAll.Text = "GetAll Category";
         this.btnGetAll.UseVisualStyleBackColor = true;
         this.btnGetAll.Click += new System.EventHandler(this.btnGetAll_Click);
         // 
         // btnGetById
         // 
         this.btnGetById.Location = new System.Drawing.Point(26, 39);
         this.btnGetById.Name = "btnGetById";
         this.btnGetById.Size = new System.Drawing.Size(100, 23);
         this.btnGetById.TabIndex = 3;
         this.btnGetById.Text = "GetCategoryBy Id";
         this.btnGetById.UseVisualStyleBackColor = true;
         this.btnGetById.Click += new System.EventHandler(this.btnGetById_Click);
         // 
         // btnAdd
         // 
         this.btnAdd.Location = new System.Drawing.Point(344, 38);
         this.btnAdd.Name = "btnAdd";
         this.btnAdd.Size = new System.Drawing.Size(100, 23);
         this.btnAdd.TabIndex = 3;
         this.btnAdd.Text = "Add Category";
         this.btnAdd.UseVisualStyleBackColor = true;
         this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
         // 
         // btnDelete
         // 
         this.btnDelete.Location = new System.Drawing.Point(132, 39);
         this.btnDelete.Name = "btnDelete";
         this.btnDelete.Size = new System.Drawing.Size(100, 23);
         this.btnDelete.TabIndex = 3;
         this.btnDelete.Text = "Delete Category";
         this.btnDelete.UseVisualStyleBackColor = true;
         this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
         // 
         // btnUpdate
         // 
         this.btnUpdate.Location = new System.Drawing.Point(238, 39);
         this.btnUpdate.Name = "btnUpdate";
         this.btnUpdate.Size = new System.Drawing.Size(100, 23);
         this.btnUpdate.TabIndex = 3;
         this.btnUpdate.Text = "Update Category";
         this.btnUpdate.UseVisualStyleBackColor = true;
         this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
         // 
         // txtName
         // 
         this.txtName.Location = new System.Drawing.Point(344, 68);
         this.txtName.Name = "txtName";
         this.txtName.Size = new System.Drawing.Size(100, 20);
         this.txtName.TabIndex = 4;
         // 
         // txtId
         // 
         this.txtId.Location = new System.Drawing.Point(26, 68);
         this.txtId.Name = "txtId";
         this.txtId.Size = new System.Drawing.Size(312, 20);
         this.txtId.TabIndex = 4;
         this.txtId.Text = "1";
         // 
         // Form1
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(800, 450);
         this.Controls.Add(this.txtId);
         this.Controls.Add(this.txtName);
         this.Controls.Add(this.btnUpdate);
         this.Controls.Add(this.btnDelete);
         this.Controls.Add(this.btnAdd);
         this.Controls.Add(this.btnGetById);
         this.Controls.Add(this.btnGetAll);
         this.Controls.Add(this.txtUri);
         this.Controls.Add(this.txtResponse);
         this.Controls.Add(this.btnOku);
         this.Name = "Form1";
         this.Text = "Form1";
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion

      private System.Windows.Forms.Button btnOku;
      private System.Windows.Forms.TextBox txtResponse;
      private System.Windows.Forms.TextBox txtUri;
      private System.Windows.Forms.Button btnGetAll;
      private System.Windows.Forms.Button btnGetById;
      private System.Windows.Forms.Button btnAdd;
      private System.Windows.Forms.Button btnDelete;
      private System.Windows.Forms.Button btnUpdate;
      private System.Windows.Forms.TextBox txtName;
      private System.Windows.Forms.TextBox txtId;
   }
}

