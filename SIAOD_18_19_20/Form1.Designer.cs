namespace SAOD18;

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
        addNew = new Button();
        clearQueue = new Button();
        getMax = new Button();
        createQueue = new Button();
        newNum = new NumericUpDown();
        changePriority = new Button();
        label1 = new Label();
        numericUpDown2 = new NumericUpDown();
        label2 = new Label();
        numericUpDown3 = new NumericUpDown();
        label3 = new Label();
        dataGridView1 = new DataGridView();
        label4 = new Label();
        dataGridView2 = new DataGridView();
        dataGridView3 = new DataGridView();
        label5 = new Label();
        exit = new Button();
        ((System.ComponentModel.ISupportInitialize)newNum).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numericUpDown3).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
        SuspendLayout();
        // 
        // addNew
        // 
        addNew.Location = new Point(14, 63);
        addNew.Margin = new Padding(3, 4, 3, 4);
        addNew.Name = "addNew";
        addNew.Size = new Size(287, 31);
        addNew.TabIndex = 0;
        addNew.Text = "Вставить новый";
        addNew.UseVisualStyleBackColor = true;
        addNew.Click += addNew_Click;
        // 
        // clearQueue
        // 
        clearQueue.Location = new Point(307, 16);
        clearQueue.Margin = new Padding(3, 4, 3, 4);
        clearQueue.Name = "clearQueue";
        clearQueue.Size = new Size(305, 35);
        clearQueue.TabIndex = 1;
        clearQueue.Text = "Очистить очередь";
        clearQueue.UseVisualStyleBackColor = true;
        clearQueue.Click += clearQueue_Click;
        // 
        // getMax
        // 
        getMax.Location = new Point(619, 16);
        getMax.Margin = new Padding(3, 4, 3, 4);
        getMax.Name = "getMax";
        getMax.Size = new Size(287, 35);
        getMax.TabIndex = 2;
        getMax.Text = "Извлечь наибольший";
        getMax.UseVisualStyleBackColor = true;
        getMax.Click += getMax_Click;
        // 
        // createQueue
        // 
        createQueue.Location = new Point(14, 16);
        createQueue.Margin = new Padding(3, 4, 3, 4);
        createQueue.Name = "createQueue";
        createQueue.Size = new Size(287, 35);
        createQueue.TabIndex = 3;
        createQueue.Text = "Создать очередь";
        createQueue.UseVisualStyleBackColor = true;
        createQueue.Click += createQueue_Click;
        // 
        // newNum
        // 
        newNum.Location = new Point(307, 63);
        newNum.Margin = new Padding(3, 4, 3, 4);
        newNum.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
        newNum.Name = "newNum";
        newNum.Size = new Size(72, 27);
        newNum.TabIndex = 4;
        newNum.Value = new decimal(new int[] { 10, 0, 0, 0 });
        // 
        // changePriority
        // 
        changePriority.Location = new Point(466, 63);
        changePriority.Margin = new Padding(3, 4, 3, 4);
        changePriority.Name = "changePriority";
        changePriority.Size = new Size(226, 32);
        changePriority.TabIndex = 5;
        changePriority.Text = "Изменить приоритет";
        changePriority.UseVisualStyleBackColor = true;
        changePriority.Click += changePriority_Click;
        // 
        // label1
        // 
        label1.Location = new Point(698, 65);
        label1.Name = "label1";
        label1.Size = new Size(22, 32);
        label1.TabIndex = 6;
        label1.Text = "c";
        // 
        // numericUpDown2
        // 
        numericUpDown2.Location = new Point(726, 66);
        numericUpDown2.Margin = new Padding(3, 4, 3, 4);
        numericUpDown2.Name = "numericUpDown2";
        numericUpDown2.Size = new Size(66, 27);
        numericUpDown2.TabIndex = 7;
        // 
        // label2
        // 
        label2.Location = new Point(798, 68);
        label2.Name = "label2";
        label2.Size = new Size(30, 31);
        label2.TabIndex = 8;
        label2.Text = "на";
        // 
        // numericUpDown3
        // 
        numericUpDown3.Location = new Point(834, 67);
        numericUpDown3.Margin = new Padding(3, 4, 3, 4);
        numericUpDown3.Name = "numericUpDown3";
        numericUpDown3.Size = new Size(66, 27);
        numericUpDown3.TabIndex = 9;
        // 
        // label3
        // 
        label3.Location = new Point(18, 109);
        label3.Name = "label3";
        label3.Size = new Size(887, 45);
        label3.TabIndex = 10;
        label3.Text = "Представление в виде массива";
        label3.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // dataGridView1
        // 
        dataGridView1.BackgroundColor = SystemColors.ControlLightLight;
        dataGridView1.ColumnHeadersHeight = 20;
        dataGridView1.Location = new Point(18, 159);
        dataGridView1.Margin = new Padding(3, 4, 3, 4);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.RowHeadersWidth = 51;
        dataGridView1.Size = new Size(859, 43);
        dataGridView1.TabIndex = 11;
        // 
        // label4
        // 
        label4.Location = new Point(18, 220);
        label4.Name = "label4";
        label4.Size = new Size(887, 45);
        label4.TabIndex = 12;
        label4.Text = "Представление в виде дерева";
        label4.TextAlign = ContentAlignment.TopCenter;
        // 
        // dataGridView2
        // 
        dataGridView2.BackgroundColor = SystemColors.ControlLightLight;
        dataGridView2.ColumnHeadersHeight = 20;
        dataGridView2.Location = new Point(18, 257);
        dataGridView2.Margin = new Padding(3, 4, 3, 4);
        dataGridView2.Name = "dataGridView2";
        dataGridView2.RowHeadersWidth = 51;
        dataGridView2.Size = new Size(859, 163);
        dataGridView2.TabIndex = 13;
        // 
        // dataGridView3
        // 
        dataGridView3.BackgroundColor = SystemColors.ControlLightLight;
        dataGridView3.ColumnHeadersHeight = 20;
        dataGridView3.Location = new Point(18, 473);
        dataGridView3.Margin = new Padding(3, 4, 3, 4);
        dataGridView3.Name = "dataGridView3";
        dataGridView3.RowHeadersWidth = 51;
        dataGridView3.Size = new Size(859, 43);
        dataGridView3.TabIndex = 14;
        // 
        // label5
        // 
        label5.Location = new Point(18, 424);
        label5.Name = "label5";
        label5.Size = new Size(887, 45);
        label5.TabIndex = 15;
        label5.Text = "Результат выборки";
        label5.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // exit
        // 
        exit.Location = new Point(352, 539);
        exit.Margin = new Padding(3, 4, 3, 4);
        exit.Name = "exit";
        exit.Size = new Size(226, 32);
        exit.TabIndex = 16;
        exit.Text = "Выход";
        exit.UseVisualStyleBackColor = true;
        exit.Click += exit_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Control;
        ClientSize = new Size(914, 600);
        Controls.Add(exit);
        Controls.Add(label5);
        Controls.Add(dataGridView3);
        Controls.Add(dataGridView2);
        Controls.Add(label4);
        Controls.Add(dataGridView1);
        Controls.Add(label3);
        Controls.Add(numericUpDown3);
        Controls.Add(label2);
        Controls.Add(numericUpDown2);
        Controls.Add(label1);
        Controls.Add(changePriority);
        Controls.Add(newNum);
        Controls.Add(createQueue);
        Controls.Add(getMax);
        Controls.Add(clearQueue);
        Controls.Add(addNew);
        Location = new Point(15, 15);
        Margin = new Padding(3, 4, 3, 4);
        Name = "Form1";
        Text = "Фомин 24ВП1";
        ((System.ComponentModel.ISupportInitialize)newNum).EndInit();
        ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
        ((System.ComponentModel.ISupportInitialize)numericUpDown3).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.DataGridView dataGridView3;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Button exit;

    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.DataGridView dataGridView2;

    private System.Windows.Forms.Button addNew;
    private System.Windows.Forms.Button clearQueue;
    private System.Windows.Forms.Button getMax;
    private System.Windows.Forms.Button createQueue;
    private System.Windows.Forms.NumericUpDown newNum;
    private System.Windows.Forms.Button changePriority;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.NumericUpDown numericUpDown2;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.NumericUpDown numericUpDown3;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.DataGridView dataGridView1;

    #endregion
}