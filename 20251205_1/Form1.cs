using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;


namespace _20251205_1
{
    public partial class Form1 : Form
    {
        Dictionary<string, string> idPw = new Dictionary<string, string>();
        Dictionary<string, string> idPhone = new Dictionary<string, string>();
        public Form1()
        {
            InitializeComponent();

            btnLoad.Click += btnLoad_Click;
            btnLogin.Click += btnLogin_Click;

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "텍스트 파일 (*.txt)|*.txt|모든 파일 (*.*)|*.*";


            if (ofd.ShowDialog() == DialogResult.OK)
            {
                using (StreamReader sr = new StreamReader(ofd.FileName))
                {   
                    idPw.Clear();
                    idPhone.Clear();

                    while (!sr.EndOfStream)
                    {
                        string line = sr.ReadLine();
                        string[] parts = line.Split(' ');

                        string id = parts[0];
                        string pw = parts[1];
                        string phone = parts.Length >= 3 ? parts[2].Trim() : null;

                        idPw[id] = pw;
                        idPhone[id] = phone;
                    }
                }

                MessageBox.Show("파일 로딩 완료!");
            }
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string id = txtId.Text;
            string pw = txtPw.Text;

            // ID 존재 확인
            if (!idPw.ContainsKey(id))
            {
                MessageBox.Show("로그인 실패: 존재하지 않는 아이디입니다.");
                return;
            }

            // PW 확인
            if (idPw[id] != pw)
            {
                MessageBox.Show("로그인 실패: 비밀번호가 틀렸습니다.");
                return;
            }

            // 성공!
            string phone = idPhone[id] ?? "전화번호 없음";
            MessageBox.Show($"로그인 성공!\n아이디: {id}\n전화번호: {phone}");
        }

    }

}
