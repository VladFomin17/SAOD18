namespace SAOD18;

public partial class Form1 : Form
{
    private const int DATAGRID1_3_ROWS = 1;
    private const int DATAGRID2_ROWS = 4;
    private const int DATAGRID_COLUMNS = 15;
    private const int WIDTH = 50;
    private const int HEIGHT = 30;
    private const int MAX_ELEMENTS = 15;


    private int[] A;
    private Random rnd;
    
    public Form1()
    {
        InitializeComponent();
     
        dataGridView1.ColumnHeadersVisible = false;
        dataGridView1.RowHeadersVisible = false;
        dataGridView1.RowCount = DATAGRID1_3_ROWS;
        dataGridView1.ColumnCount = DATAGRID_COLUMNS;

        dataGridView1.ScrollBars = ScrollBars.None;
        
        dataGridView1.ReadOnly = true;
        dataGridView1.Rows[0].Height = HEIGHT;
        for (int i = 0; i < DATAGRID_COLUMNS; i++)
        {
            dataGridView1.Columns[i].Width = WIDTH;
        }
        
        dataGridView2.ColumnHeadersVisible = false;
        dataGridView2.RowHeadersVisible = false;
        dataGridView2.RowCount = DATAGRID2_ROWS;
        dataGridView2.ColumnCount = DATAGRID_COLUMNS;
        dataGridView2.ScrollBars = ScrollBars.None;
        dataGridView2.ReadOnly = true;
        for (int i = 0; i < DATAGRID_COLUMNS; i++)
        {
            dataGridView2.Columns[i].Width = WIDTH;
        }
        for (int i = 0; i < DATAGRID2_ROWS; i++)
        {
            dataGridView2.Rows[i].Height = HEIGHT;
        }

        dataGridView3.ColumnHeadersVisible = false;
        dataGridView3.RowHeadersVisible = false;
        dataGridView3.RowCount = DATAGRID1_3_ROWS;
        dataGridView3.ColumnCount = DATAGRID_COLUMNS;
        dataGridView3.ScrollBars = ScrollBars.None;
        dataGridView3.ReadOnly = true;
        dataGridView3.Rows[0].Height = HEIGHT;
        for (int i = 0; i < DATAGRID_COLUMNS; i++)
        {
            dataGridView3.Columns[i].Width = WIDTH;
        }
        
        A = new int[MAX_ELEMENTS];
        rnd = new Random();
    }

    private void exit_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void createQueue_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < MAX_ELEMENTS; i++)
        {
            A[i] = rnd.Next(10, 100);
            heapUp(i);
        }

        clearTabs();
        ShowArrayAndQueue();
    }

    private void ShowArrayAndQueue()
    {
        for (int i = 0; i < MAX_ELEMENTS; i++)
        {
            dataGridView1.Rows[0].Cells[i].Value = A[i];
        }
        Print();
    }
    
    private void Print()
    {
        int index = 0;
        int levels = (int)Math.Ceiling(Math.Log(MAX_ELEMENTS + 1, 2));
        for (int level = 0; level < levels; level++)
        {
            int baseStep = (int)Math.Pow(2, levels - 1);
            int elements = (int)Math.Pow(2, level);
            int step = baseStep / elements;
            int col = step - 1;

            for (int i = 0; i < elements && index < MAX_ELEMENTS; i++)
            {
                if (A[index] != 0)
                    dataGridView2.Rows[level].Cells[col].Value = A[index];

                col += step * 2;
                index++;
            }
        }
    }

    private void clearTabs()
    {
        for (int r = 0; r < DATAGRID2_ROWS; r++)
            for (int c = 0; c < DATAGRID_COLUMNS; c++)
                dataGridView2.Rows[r].Cells[c].Value = null;

        for (int i = 0; i < MAX_ELEMENTS; i++)
            dataGridView3.Rows[0].Cells[i].Value = null;
        for (int i = 0; i < MAX_ELEMENTS; i++)
            dataGridView1.Rows[0].Cells[i].Value = null;
    }

    private void clearQueue_Click(object sender, EventArgs e)
    {
        Array.Clear(A, 0, A.Length);
        clearTabs();
    }

    private void heapUp(int k)
    {
        while (k > 0 && A[(k - 1) / 2] < A[k])
        {
            (A[k], A[(k - 1) / 2]) = (A[(k - 1) / 2], A[k]);

            k = (k - 1) / 2;
        }
    }
}