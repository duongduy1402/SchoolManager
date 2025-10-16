using Banshee.StudentManager.DAL.Entities;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Banshee.StudentManager
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    // MỖI MÀN HÌNH TA DESIGN BẢN CHẤT LÀ 1 CLASS
    // CLASS NÀY DẠNG HÌNH CHỮ NHẬT, DÀI RỘNG ĂN THEO MÀN HÌNH CHUẨN CỦA HĐH WINDOWS, NÓ LÀ CLASS CON CỦA MÀN HÌNH CUẨN CỦA WINDOWS
    //Java          class Dog         extends Animal
    // class Window có các hàm ...
    //                     có phần render ra UI trên desktop của mình, phần này ko cần lo, HĐH Windows lo hết, bạn chỉ cần gọi hàm .Show() là xog
    //                .ShowDialog() -> hiện cửa sổ dưới dạng hộp thoại, ko cho tương tác với cửa sổ khác
    //FE: gọi là overlay & modal
    public partial class MainWindow : Window    // class đại diện cho mỗi cửa sổ trong HĐH Windows
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        //private void ChangeLabelButton_Click(object sender, RoutedEventArgs e)
        //{
        //    // đổi chữ trên nút bấm của thằng nút bấm ShowDetail - obj đặt tên theo Prop
        //    ShowDetailButton.Content = "Banshee";
        //}

        private void QuitButton_Click(object sender, RoutedEventArgs e)
        {
            // nhấn nút quit tắt app
            // trc khi qut, hỏi 1 câu Are you sure?
            // khi xóa phải confirm??? => quên trừ điểm
            // học kỹ thuật viết confirm
            // OOP mọi nơi, câu hỏi, màn hình confirm cx là class
            // câu trả lời cx là object, class luôn
            // màn hình hỏi đáp có màu sắc, dàn nút bấm YES, NO, CANCEL, OK cx là class, object
           MessageBoxResult answer = MessageBox.Show("Are you sure?", "Confirm?", MessageBoxButton.YesNo, MessageBoxImage.Question); // hiện hộp thoại hỏi
            if (answer == MessageBoxResult.Yes)
            {

                Application.Current.Shutdown(); // tắt app
            }
            
        }

        //private void ShowDetailButton_Click(object sender, RoutedEventArgs e)
        //{
        //    // show màn hình detail, nó là 1 class, vậy ta cần kháo báo biến và new nó, sau đó gọi hàm render
        //    // DetailWindow detail = new DetailWindow();
        //    DetailWindow detail = new(); // cách khác
        //    // mày kế thừa class Window chuẩn nên mày có sẵn hàm .Show() và hàm .ShowDialog()

        //    //detail.ShowDialog(); // phải tắt detail mới đc về main
        //    detail.Show(); // có thể tương tác cả 2 cửa sổ
        //    // ẩn thằng main đi
        //    //this.Hide(); // class Window chuẩn có Show() thì có hàm Hide()

        //    // Ẩn LOGIN VÀ SHOW MAIN, TỪ MAIN SANG DETAIL
        //}

        private void LoadDataButton_Click(object sender, RoutedEventArgs e)
        {
            // chuẩn bị list student và đưa cho DATA GRID là xog
            List<Student> bag = new();
            bag.Add(new Student() {Id = "SE01", Name = "An", Yob = 2005, Gpa = 8.6 });
            bag.Add(new Student() { Id = "SE02", Name = "Dương", Yob = 2006, Gpa = 8.0 });
            bag.Add(new Student() { Id = "SE03", Name = "Hoàng", Yob = 2007, Gpa = 8.9 });
            bag.Add(new Student() { Id = "SE04", Name = "Anh", Yob = 2008, Gpa = 8.7 });
            bag.Add(new Student() { Id = "SE05", Name = "Duy", Yob = 2009, Gpa = 8.5 });

            // đưa nguyên cái túi cho lưới nó fill
            StudentListDataGrid.ItemsSource = bag;

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            List<Student> bag = new();
            bag.Add(new Student() { Id = "SE01", Name = "An", Yob = 2005, Gpa = 8.6 });
            bag.Add(new Student() { Id = "SE02", Name = "Dương", Yob = 2006, Gpa = 8.0 });
            bag.Add(new Student() { Id = "SE03", Name = "Hoàng", Yob = 2007, Gpa = 8.9 });
            bag.Add(new Student() { Id = "SE04", Name = "Anh", Yob = 2008, Gpa = 8.7 });
            bag.Add(new Student() { Id = "SE05", Name = "Duy", Yob = 2009, Gpa = 8.5 });

            
            StudentListDataGrid.ItemsSource = bag;
        }
       
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            // bắt đc xem user có chọn 1 dòng hay ko, nếu có show dòng đó ra
            // sau đó sẽ xóa, nhớ confirm
            // bắt 1 dòng cần xóa bẩn chất đó là 1 student, ta sẽ móc vào Student này qua biến Student, tham chiếu
            // ép kiểu dòng đc chọn thành 1 Student, toán tử AS
            Student? selected = StudentListDataGrid.SelectedItem as Student;
            if(selected == null)
            {
                MessageBox.Show("Please select a row before deleting", "Select one", MessageBoxButton.OK, MessageBoxImage.Error);
                return; //ko làm j cả, chửi nếu ko chọn dòng mà bấm nút xóa
            }
            MessageBox.Show("You want to delete this row: " + selected.ToString());

            // are u sure 
            MessageBoxResult answer = MessageBox.Show("Are u sure?", "Confirm?", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer == MessageBoxResult.No)
            {
                return;
            }

            // Xóa student khỏi danh sách và cập nhật DataGrid
            var students = StudentListDataGrid.ItemsSource as List<Student>;
            if (students != null)
            {
                students.Remove(selected);
                StudentListDataGrid.ItemsSource = null;
                StudentListDataGrid.ItemsSource = students;
            
        }
    }
    }
}