namespace WinFormsApp1;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
        listBox1 = new System.Windows.Forms.ListBox();
        label1 = new System.Windows.Forms.Label();
        checkBox1 = new System.Windows.Forms.CheckBox();
        button1 = new System.Windows.Forms.Button();
        label2 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        textBox1 = new System.Windows.Forms.TextBox();
        textBox2 = new System.Windows.Forms.TextBox();
        label4 = new System.Windows.Forms.Label();
        textBox3 = new System.Windows.Forms.TextBox();
        label5 = new System.Windows.Forms.Label();
        label6 = new System.Windows.Forms.Label();
        label7 = new System.Windows.Forms.Label();
        comboBox1 = new System.Windows.Forms.ComboBox();
        comboBox2 = new System.Windows.Forms.ComboBox();
        comboBox3 = new System.Windows.Forms.ComboBox();
        textBox4 = new System.Windows.Forms.TextBox();
        dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
        monthCalendar1 = new System.Windows.Forms.MonthCalendar();
        groupBox1 = new System.Windows.Forms.GroupBox();
        radioButton3 = new System.Windows.Forms.RadioButton();
        radioButton2 = new System.Windows.Forms.RadioButton();
        radioButton1 = new System.Windows.Forms.RadioButton();
        label8 = new System.Windows.Forms.Label();
        label9 = new System.Windows.Forms.Label();
        label10 = new System.Windows.Forms.Label();
        label11 = new System.Windows.Forms.Label();
        groupBox1.SuspendLayout();
        SuspendLayout();
        // 
        // listBox1
        // 
        listBox1.FormattingEnabled = true;
        listBox1.Location = new System.Drawing.Point(44, 46);
        listBox1.Name = "listBox1";
        listBox1.Size = new System.Drawing.Size(105, 94);
        listBox1.TabIndex = 0;
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(44, 26);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(104, 17);
        label1.TabIndex = 1;
        label1.Text = "Тип самолета";
        // 
        // checkBox1
        // 
        checkBox1.Appearance = System.Windows.Forms.Appearance.Button;
        checkBox1.Location = new System.Drawing.Point(154, 80);
        checkBox1.Name = "checkBox1";
        checkBox1.Size = new System.Drawing.Size(76, 29);
        checkBox1.TabIndex = 2;
        checkBox1.Text = "Добавить";
        checkBox1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        checkBox1.UseVisualStyleBackColor = true;
        // 
        // button1
        // 
        button1.Location = new System.Drawing.Point(155, 115);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(75, 26);
        button1.TabIndex = 3;
        button1.Text = "Удалить";
        button1.UseVisualStyleBackColor = true;
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(44, 159);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(96, 18);
        label2.TabIndex = 4;
        label2.Text = "Тип самолета";
        // 
        // label3
        // 
        label3.Location = new System.Drawing.Point(156, 159);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(105, 19);
        label3.TabIndex = 5;
        label3.Text = "Бортовой номер";
        // 
        // textBox1
        // 
        textBox1.Location = new System.Drawing.Point(44, 183);
        textBox1.Multiline = true;
        textBox1.Name = "textBox1";
        textBox1.Size = new System.Drawing.Size(96, 50);
        textBox1.TabIndex = 6;
        // 
        // textBox2
        // 
        textBox2.Location = new System.Drawing.Point(156, 183);
        textBox2.Multiline = true;
        textBox2.Name = "textBox2";
        textBox2.Size = new System.Drawing.Size(96, 50);
        textBox2.TabIndex = 7;
        // 
        // label4
        // 
        label4.Location = new System.Drawing.Point(44, 236);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(122, 25);
        label4.TabIndex = 8;
        label4.Text = "Тип/номер";
        // 
        // textBox3
        // 
        textBox3.Location = new System.Drawing.Point(44, 264);
        textBox3.Multiline = true;
        textBox3.Name = "textBox3";
        textBox3.Size = new System.Drawing.Size(123, 115);
        textBox3.TabIndex = 9;
        // 
        // label5
        // 
        label5.Location = new System.Drawing.Point(285, 9);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(87, 21);
        label5.TabIndex = 10;
        label5.Text = "Направление";
        // 
        // label6
        // 
        label6.Location = new System.Drawing.Point(390, 9);
        label6.Name = "label6";
        label6.Size = new System.Drawing.Size(131, 21);
        label6.TabIndex = 11;
        label6.Text = "Расположение кресла";
        // 
        // label7
        // 
        label7.Location = new System.Drawing.Point(547, 9);
        label7.Name = "label7";
        label7.Size = new System.Drawing.Size(109, 21);
        label7.TabIndex = 12;
        label7.Text = "Тип питания";
        // 
        // comboBox1
        // 
        comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
        comboBox1.FormattingEnabled = true;
        comboBox1.Location = new System.Drawing.Point(285, 33);
        comboBox1.Name = "comboBox1";
        comboBox1.Size = new System.Drawing.Size(83, 23);
        comboBox1.TabIndex = 13;
        // 
        // comboBox2
        // 
        comboBox2.FormattingEnabled = true;
        comboBox2.Location = new System.Drawing.Point(390, 33);
        comboBox2.Name = "comboBox2";
        comboBox2.Size = new System.Drawing.Size(120, 23);
        comboBox2.TabIndex = 14;
        // 
        // comboBox3
        // 
        comboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        comboBox3.FormattingEnabled = true;
        comboBox3.Location = new System.Drawing.Point(547, 33);
        comboBox3.Name = "comboBox3";
        comboBox3.Size = new System.Drawing.Size(93, 23);
        comboBox3.TabIndex = 15;
        // 
        // textBox4
        // 
        textBox4.Location = new System.Drawing.Point(288, 101);
        textBox4.Multiline = true;
        textBox4.Name = "textBox4";
        textBox4.Size = new System.Drawing.Size(137, 82);
        textBox4.TabIndex = 16;
        // 
        // dateTimePicker1
        // 
        dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Time;
        dateTimePicker1.Location = new System.Drawing.Point(450, 98);
        dateTimePicker1.Name = "dateTimePicker1";
        dateTimePicker1.Size = new System.Drawing.Size(126, 23);
        dateTimePicker1.TabIndex = 17;
        // 
        // monthCalendar1
        // 
        monthCalendar1.Location = new System.Drawing.Point(450, 133);
        monthCalendar1.Name = "monthCalendar1";
        monthCalendar1.TabIndex = 18;
        // 
        // groupBox1
        // 
        groupBox1.Controls.Add(radioButton3);
        groupBox1.Controls.Add(radioButton2);
        groupBox1.Controls.Add(radioButton1);
        groupBox1.Location = new System.Drawing.Point(656, 98);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new System.Drawing.Size(116, 116);
        groupBox1.TabIndex = 19;
        groupBox1.TabStop = false;
        groupBox1.Text = "Format";
        // 
        // radioButton3
        // 
        radioButton3.Appearance = System.Windows.Forms.Appearance.Button;
        radioButton3.Location = new System.Drawing.Point(6, 82);
        radioButton3.Name = "radioButton3";
        radioButton3.Size = new System.Drawing.Size(104, 24);
        radioButton3.TabIndex = 2;
        radioButton3.Text = "Короткий";
        radioButton3.UseVisualStyleBackColor = true;
        // 
        // radioButton2
        // 
        radioButton2.Appearance = System.Windows.Forms.Appearance.Button;
        radioButton2.Location = new System.Drawing.Point(6, 52);
        radioButton2.Name = "radioButton2";
        radioButton2.Size = new System.Drawing.Size(104, 24);
        radioButton2.TabIndex = 1;
        radioButton2.Text = "Средний";
        radioButton2.UseVisualStyleBackColor = true;
        // 
        // radioButton1
        // 
        radioButton1.Appearance = System.Windows.Forms.Appearance.Button;
        radioButton1.Checked = true;
        radioButton1.Location = new System.Drawing.Point(6, 22);
        radioButton1.Name = "radioButton1";
        radioButton1.Size = new System.Drawing.Size(104, 24);
        radioButton1.TabIndex = 0;
        radioButton1.TabStop = true;
        radioButton1.Text = "Длинный";
        radioButton1.UseVisualStyleBackColor = true;
        // 
        // label8
        // 
        label8.Location = new System.Drawing.Point(173, 272);
        label8.Name = "label8";
        label8.Size = new System.Drawing.Size(100, 23);
        label8.TabIndex = 20;
        label8.Text = "Дата вылета";
        // 
        // label9
        // 
        label9.Location = new System.Drawing.Point(173, 295);
        label9.Name = "label9";
        label9.Size = new System.Drawing.Size(100, 23);
        label9.TabIndex = 21;
        label9.Text = "Время вылета";
        // 
        // label10
        // 
        label10.Location = new System.Drawing.Point(288, 272);
        label10.Name = "label10";
        label10.Size = new System.Drawing.Size(100, 23);
        label10.TabIndex = 22;
        label10.Text = "label10";
        // 
        // label11
        // 
        label11.Location = new System.Drawing.Point(288, 295);
        label11.Name = "label11";
        label11.Size = new System.Drawing.Size(100, 23);
        label11.TabIndex = 23;
        label11.Text = "label11";
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(label11);
        Controls.Add(label10);
        Controls.Add(label9);
        Controls.Add(label8);
        Controls.Add(groupBox1);
        Controls.Add(monthCalendar1);
        Controls.Add(dateTimePicker1);
        Controls.Add(textBox4);
        Controls.Add(comboBox3);
        Controls.Add(comboBox2);
        Controls.Add(comboBox1);
        Controls.Add(label7);
        Controls.Add(label6);
        Controls.Add(label5);
        Controls.Add(textBox3);
        Controls.Add(label4);
        Controls.Add(textBox2);
        Controls.Add(textBox1);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(button1);
        Controls.Add(checkBox1);
        Controls.Add(label1);
        Controls.Add(listBox1);
        Text = "Лабораторная работа №11";
        groupBox1.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Label label8;
    private System.Windows.Forms.Label label9;
    private System.Windows.Forms.Label label10;
    private System.Windows.Forms.Label label11;

    private System.Windows.Forms.RadioButton radioButton2;
    private System.Windows.Forms.RadioButton radioButton3;

    private System.Windows.Forms.RadioButton radioButton1;

    private System.Windows.Forms.GroupBox groupBox1;

    private System.Windows.Forms.MonthCalendar monthCalendar1;

    private System.Windows.Forms.DateTimePicker dateTimePicker1;

    private System.Windows.Forms.TextBox textBox4;

    private System.Windows.Forms.ComboBox comboBox1;
    private System.Windows.Forms.ComboBox comboBox2;
    private System.Windows.Forms.ComboBox comboBox3;

    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.Label label7;

    private System.Windows.Forms.TextBox textBox3;

    private System.Windows.Forms.Label label4;

    private System.Windows.Forms.TextBox textBox1;
    private System.Windows.Forms.TextBox textBox2;

    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.Button button1;

    private System.Windows.Forms.CheckBox checkBox1;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.ListBox listBox1;

    #endregion
}