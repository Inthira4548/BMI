using System.Drawing;

namespace BMI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        
            
        {
            // ตรวจน้ำหนัก
            if (!double.TryParse(txtWeight.Text, out double weight) || weight <= 0)
            {
                MessageBox.Show("กรุณากรอกน้ำหนักเป็นตัวเลข");
                return;
            }

            // ตรวจส่วนสูง
            if (!double.TryParse(txtHeight.Text, out double height) || height <= 0)
            {
                MessageBox.Show("กรุณากรอกส่วนสูงเป็นตัวเลข");
                return;
            }

            // คำนวณ BMI
            double heightMeter = height / 100;
            double bmi = weight / (heightMeter * heightMeter);

            txtBMI.Text = bmi.ToString("0.00");

            // แปลผล BMI
            if (bmi < 18.5)
            {
                txtResult.ForeColor = Color.DeepSkyBlue; // ฟ้าพาสเทล
                txtResult.Text =
                    "สถานะ: ผอมเกินไป\n\n" +
                    "น้ำหนักน้อยกว่าปกติก็ไม่ค่อยดี หากคุณสูงมากแต่น้ำหนักน้อยเกินไป " +
                    "อาจเสี่ยงต่อการได้รับสารอาหารไม่เพียงพอ หรือได้รับพลังงานไม่เพียงพอ\n" +
                    "ส่งผลให้ร่างกายอ่อนเพลียง่าย\n\n" +
                    "ควรรับประทานอาหารให้เพียงพอ และออกกำลังกายเสริมสร้างกล้ามเนื้อค่ะ ";
            }
            else if (bmi >= 18.5 && bmi <= 24)
            {
                txtResult.ForeColor = Color.MediumSeaGreen; // เขียวพาสเทล
                txtResult.Text =
                    "สถานะ: น้ำหนักปกติ เหมาะสม\n\n" +
                    "น้ำหนักที่เหมาะสมสำหรับคนไทยคือค่า BMI ระหว่าง 18.5–24 อยู่ในเกณฑ์ดีมากค่ะ 💚\n" +
                    "มีความเสี่ยงต่อโรคต่าง ๆ ต่ำที่สุด\n\n" +
                    "ควรรักษาระดับนี้ไว้ และตรวจสุขภาพประจำปีนะคะ ";
            }
            else if (bmi >= 25 && bmi <= 29.9)
            {
                txtResult.ForeColor = Color.MediumOrchid; // ม่วงพาสเทล
                txtResult.Text =
                    "สถานะ: อ้วน (ระดับหนึ่ง)\n\n" +
                    "ถึงแม้จะยังไม่จัดว่าอ้วนมาก แต่ก็มีความเสี่ยงต่อ\n" +
                    "- โรคเบาหวาน\n" +
                    "- ความดันโลหิตสูง\n\n" +
                    "ควรปรับพฤติกรรมการทานอาหาร และออกกำลังกายอย่างสม่ำเสมอค่ะ ";
            }
            else if (bmi >= 30 && bmi <= 39.9)
            {
                txtResult.ForeColor = Color.Goldenrod; // เหลืองพาสเทล
                txtResult.Text =
                    "สถานะ: อ้วนมาก\n\n" +
                    "ค่อนข้างอันตราย และเสี่ยงต่อการเกิดโรคร้ายแรงที่มาพร้อมกับความอ้วน\n" +
                    "หากค่า BMI อยู่ในระดับนี้ ควรเริ่มปรับพฤติกรรมอย่างจริงจังค่ะ\n\n" +
                    "- ควบคุมอาหาร\n" +
                    "- ออกกำลังกาย\n" +
                    "และถ้าสูงกว่า 40 จะเสี่ยงมากขึ้นค่ะ ";
            }
            else if (bmi >= 40)
            {
                txtResult.ForeColor = Color.HotPink; // ชมพูพาสเทล
                txtResult.Text =
                    "สถานะ: อ้วนขั้นอันตราย\n\n" +
                    "ค่า BMI สูงกว่า 40.0 ถือว่าเสี่ยงมาก ๆ ค่ะ ❗\n\n" +
                    "ควรรีบตรวจสุขภาพ และปรึกษาแพทย์เพื่อวางแผนการลดน้ำหนัก\n" +
                    "เพื่อลดความเสี่ยงต่อโรคร้ายแรงต่าง ๆ";
            }
        }

    }
    

    
}


