using ComFun;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sudoku
{
    public partial class MainForm : Form
    {
        //填充因子
        private int[] num = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        //临时数组
        private ArrayList aTemp = new ArrayList();

        ////检查列表（横）
        //private ArrayList checkListRow = new ArrayList();
        ////检查列表（列）
        //private ArrayList checkListColum = new ArrayList();
        //检查列表（总）
        private ArrayList checkList = new ArrayList();
        private string filePath="D:\\JiuGongGe.CSV";
        //private ArrayList a1 = new ArrayList();
        //private ArrayList a2 = new ArrayList();
        //private ArrayList a3 = new ArrayList();
        //private ArrayList a4 = new ArrayList();
        //private ArrayList a5 = new ArrayList();
        //private ArrayList a6 = new ArrayList();
        //private ArrayList a7 = new ArrayList();
        //private ArrayList a8 = new ArrayList();
        //private ArrayList a9 = new ArrayList();

        private int[,] arrayList = new int[9,9];

        //
        public MainForm()
        {
            InitializeComponent();
        }
        void initArray()
        {
            try
            {
                bool cancleFlag = false;
                bool breakFlag = false;
                while (!cancleFlag)
                {
                    breakFlag = false;

                    for (int ii = 0; ii < 9; ii++)
                    {
                        for (int jj = 0; jj < 9; jj++)
                        {
                            arrayList[ii, jj] = 0;
                        }
                    }


                    //
                    for (int gongCount = 1; gongCount <= 9; gongCount++)
                    {
                        if (breakFlag)
                        {
                            break;
                        }
                        //添加本宫已选的数
                        int startRow = 0;
                        int startCol = 0;
                        if (gongCount <= 3)
                        {
                            startRow = 1;
                            startCol = (gongCount - 1) * 3 + 1;
                        }
                        else if (gongCount > 3 && gongCount <= 6)
                        {
                            startRow = 4;
                            startCol = (gongCount - 3 - 1) * 3 + 1;
                        }
                        else
                        {
                            startRow = 7;
                            startCol = (gongCount - 6 - 1) * 3 + 1;
                        }
                        int randomNum = 0;
                        for (int rowIdx = startRow; rowIdx < startRow + 3; rowIdx++)
                        {
                            if (breakFlag)
                            {
                                break;
                            }

                            for (int colIdx = startCol; colIdx < startCol + 3; colIdx++)
                            {
                                //initTempArray();
                                initCheckList(rowIdx, colIdx, gongCount);
                                randomNum = GetRandomNum(checkList);
                                if (randomNum == 0)
                                {
                                    //ArrayToString();
                                    breakFlag = true;
                                    break;
                                }
                                else if (randomNum > 0 && rowIdx == 9 && colIdx == 9)
                                {
                                    cancleFlag = true;
                                }
                                arrayList[rowIdx - 1, colIdx - 1] = randomNum;
                                //checkList.Add(arrayList[0, 0]);
                            }
                        }

                        ArrayToString();
                    }
                }
                //System.Console.WriteLine("good.");
                Logger.LogWriter("\n" + "答案");

            }
            catch (Exception ex)
            {

                Logger.LogWriter(ex);
            }
        }
        void initTempArray()
        {
            //aTemp.AddRange(num.ToArray());
            aTemp.Add(1);
            aTemp.Add(2);
            aTemp.Add(3);
            aTemp.Add(4);
            aTemp.Add(5);
            aTemp.Add(6);
            aTemp.Add(7);
            aTemp.Add(8);
            aTemp.Add(9);

            //System.Console.Write(ArrayToString(aTemp));
            //System.Console.Write("");
        }

        /// <summary>
        /// 初始化检查列表
        /// </summary>
        /// <param name="row">从1开始行数</param>
        /// <param name="col">从1开始列数</param>
        /// <param name="gongIdx">第几宫从1开始</param>
        void initCheckList(int row,int col,int gongIdx)
        {
            //清除检查队列
            checkList.Clear();

            for (int i = 1; i < row; i++)
            {
                checkList.Add(arrayList[i-1, col-1]);
            }
            for (int j = 1; j < col; j++)
            {
                checkList.Add(arrayList[row-1, j - 1]);
            }

            //添加本宫已选的数
            int startRow=0;
            int startCol=0;
            if (gongIdx <= 3)
            {
                startRow = 1;
                startCol = (gongIdx - 1) * 3 + 1;
            }
            else if (gongIdx > 3 && gongIdx <= 6)
            {
                startRow = 4;
                startCol = (gongIdx - 3 - 1) * 3 + 1;
            }
            else
            {
                startRow = 7;
                startCol = (gongIdx - 6 - 1) * 3 + 1;
            }
            for (int k=startRow; k < startRow+3; k++)
            {
               
                for (int m = startCol; m < startCol+3; m++)
                {
                    if (k < row)
                    {
                        checkList.Add(arrayList[k - 1, m - 1]);
                    }
                    else if (k == row)
                    {
                        if (m < col)
                        {
                            checkList.Add(arrayList[k - 1, m - 1]);
                        }
                    }
                    else
                    {
                        //do nothing 
                    }
                    
                }
            }

        }

        /// <summary>
        /// 将数组依次返回
        /// </summary>
        /// <param name="a"></param>
        /// <returns></returns>
        void ArrayToString()
        {
            string printStr = "";
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    printStr += arrayList[i, j] + "\t";
                }
                printStr += "\n";
            }
            printStr += "--------------------------------------------\n";
            //System.Console.Write(printStr);

            Logger.LogWriter("\n"+printStr);
            //System.Console.ReadKey();
        }

        /// <summary>
        /// 将数组依次返回
        /// </summary>
        /// <param name="a"></param>
        /// <returns></returns>
        string ArrayToCSV(string title)
        {
            string printStr = title+"\n";
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    if (arrayList[i, j] > 0)
                    {
                        printStr += arrayList[i, j] + ",";
                    }
                    else
                    {
                        printStr += ",";
                    }
                }
                printStr += "\n";
            }
            printStr += "--------------------------------------------\n";
            //System.Console.Write(printStr);
            return printStr;
            //Logger.LogWriter("\n" + printStr);
            //System.Console.ReadKey();
        }

        //int GetRandomNum(ArrayList a)
        //{
        //    int random = a.Count;
        //    Random r = new Random();
        //    int idx=r.Next(random);
        //    return (int)a[idx];
        //}

         /// <summary>
         /// 取得1-9之间的随机数，且不包含在checklist中
         /// </summary>
         /// <param name="b"></param>
         /// <returns></returns>
        int GetRandomNum(ArrayList b)
        {
            int random = 0;
            bool flag = true;
            while(flag)
            {
                Random r = new Random();
                random = r.Next(1,10);
                if (!b.Contains(random))
                {
                    flag=false;
                }

                //如果包含9个数字则算错了，需要重新计算
                if (b.Contains(1)&& b.Contains(2) && b.Contains(3) && b.Contains(4) 
                    && b.Contains(5) && b.Contains(6) && b.Contains(7) && b.Contains(8) && b.Contains(9))
                {
                    random = 0;
                    flag = false;

                    //System.Console.Write("not good.\n");
                    Logger.LogWriter("\n重新计算.....");
                }
            }
            return random;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                CalcTask();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Logger.LogWriter(ex);
            }

        }

        public CancellationTokenSource cts;
        public CancellationToken token = new CancellationToken();
        /// <summary>
        /// 多线程计算
        /// </summary>
        private void CalcTask()
        {
            //开启新的线程
            cts = new CancellationTokenSource();
            token = cts.Token;

            Task sendTask = Task.Factory.StartNew(() =>
            {
                try
                {
                    if (txbFileName.Text.Trim().Length > 0)
                    {
                        //if(File.Exists())
                        filePath = txbFileName.Text.Trim();
                    }

                    if (!filePath.ToUpper().EndsWith(".CSV"))
                    {
                        filePath += ".CSV";
                    }
                    //else
                    //{
                    //    txbFileName.Text = filePath;
                    //}

                    if (!File.Exists(filePath))
                    {
                        try
                        {
                            File.Create(filePath);
                        }
                        catch (Exception eX)
                        {
                            MessageBox.Show("文件路径设置不正确，请更正后再试。");
                            Logger.LogWriter(eX);
                        }
                    }
                    txbFileName.Text = filePath;

                    //this.btnCreate.Text = "正在计算...";
                    //this.btnCreate.Enabled = false;


                    btnCreate.BeginInvoke(new Action<string>(m => btnCreate.Enabled = false), "");
                    int modelCounter = Int16.Parse(txbModelCounter.Text.Trim());
                    DateTime dtTotalStart = DateTime.Now;
                    for (int i = 1; i <= modelCounter; i++)
                    {
                        //this.lbStatus.Text = $"正在计算第{i}题";
                        //lbStatus.BeginInvoke(new Action<string>(m => lbStatus.Text = m), $"正在计算第{i}题");
                        btnCreate.BeginInvoke(new Action<string>(m => btnCreate.Text = m), $"正在计算第 {i} 题");

                        DateTime dt = DateTime.Now;
                        initArray();
                        ComFun.FileEx.WriteFile(filePath, "试题" + i + "：答案", true);
                        ComFun.FileEx.WriteFile(filePath, ArrayToCSV(""), true);
                        SetBlanks();

                        DateTime dtEnd = DateTime.Now;

                        Logger.LogWriter($"第{i}题计算：");
                        Logger.LogWriter("开始时间：" + dt.ToString("yyyy-dd-MM HH:mm:ss"));
                        Logger.LogWriter("结束时间：" + dtEnd.ToString("yyyy-dd-MM HH:mm:ss"));
                        Logger.LogWriter("本题计算用时：" + (dtEnd - dt).TotalMinutes.ToString("f2") + "分钟");
                    }

                    //this.lbStatus.Text = $"计算完成";
                    btnCreate.BeginInvoke(new Action<string>(m => btnCreate.Text = m), $"计算完成,再次开始");
                    //this.btnCreate.Text = "重新计算";
                    //this.btnCreate.Enabled =true;
                    btnCreate.BeginInvoke(new Action<string>(m => btnCreate.Enabled = true), "");
                    DateTime dtTotalEnd = DateTime.Now;
                    Logger.LogWriter("开始时间：" + dtTotalStart.ToString("yyyy-dd-MM HH:mm:ss"));
                    Logger.LogWriter("结束时间：" + dtTotalEnd.ToString("yyyy-dd-MM HH:mm:ss"));
                    Logger.LogWriter("计算总共用时：" + (dtTotalEnd - dtTotalStart).TotalMinutes.ToString("f2") + "分钟");
                }
                catch (Exception ex)
                {
                    Logger.LogWriter("计算线程异常");
                    Logger.LogWriter(ex);
                    cts.Cancel();
                }
                
            }, token);

            
        }

        /// <summary>
        /// 按难度等级分级
        /// </summary>
        private void SetBlanks()
        {
            int blankCounter = 0;
            Random r = new Random();
            if (rbtnLevel1.Checked)
            {
                //清空32~40个空
                blankCounter = r.Next(32,40);
                SetBlanks2(blankCounter);
                //System.Console.WriteLine("初级试题：");
                Logger.LogWriter("\n" + "初级试题：");
                ArrayToString();

                ComFun.FileEx.WriteFile(filePath, ArrayToCSV("初级试题："), true);
            }
            else if (rbtnLevel2.Checked)
            {
                //清空40~50个空
                blankCounter = r.Next(40, 50);
                SetBlanks2(blankCounter);
                //System.Console.WriteLine("初级试题：");
                Logger.LogWriter("\n" + "中级试题：");
                ArrayToString();

                ComFun.FileEx.WriteFile(filePath, ArrayToCSV("中级试题："), true);
            }
            else if (rbtnLevel3.Checked)
            {
                //清空50~60个空
                blankCounter = r.Next(50, 60);
                SetBlanks2(blankCounter);
                //System.Console.WriteLine("初级试题：");
                Logger.LogWriter("\n" + "高级试题：");
                ArrayToString();

                ComFun.FileEx.WriteFile(filePath, ArrayToCSV("高级试题："), true);
            }
        }

        /// <summary>
        /// 按空白数量设置空白位置
        /// </summary>
        /// <param name="blankCount"></param>
        private void SetBlanks2(int blankCount)
        {
            for (int i = 0; i < blankCount; i++)
            {
                Random r = new Random();
                bool cancleFlag = false;
                while (!cancleFlag)
                {
                    int row = r.Next(1, 10);
                    int col = r.Next(1, 10);
                    if (arrayList[row - 1, col - 1] > 0)
                    {
                        cancleFlag = true;
                        arrayList[row - 1, col - 1] = 0;
                    }
                }
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (cts != null)
                {
                    cts.Cancel();
                }
            }
            catch (Exception ex)
            {
                this.lbStatus.Text = "系统停止失败:" + ex.Message;
                ComFun.Logger.LogWriter(ex);
            }
        }
    }
}
