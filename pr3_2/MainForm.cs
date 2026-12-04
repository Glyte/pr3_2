using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Npgsql;
using pr3_2.Data;
using pr3_2.Models;

namespace pr3_2
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadBrandAssets();
            LoadProjects();
        }

        private void LoadBrandAssets()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string logoPath = Path.Combine(baseDir, "Images", "logo.png");
            string iconPath = Path.Combine(baseDir, "Images", "icon.ico");

            if (File.Exists(logoPath))
            {
                logoPictureBox.Image = Image.FromFile(logoPath);
            }

            if (File.Exists(iconPath))
            {
                this.Icon = new Icon(iconPath);
            }
        }

        public void LoadProjects()
        {
            projectsFlowPanel.Controls.Clear();
            List<ProjectItem> projects = FetchProjectsFromDatabase();
            int cardWidth = projectsFlowPanel.ClientSize.Width - 45;

            foreach (ProjectItem project in projects)
            {
                Panel card = CreateProjectCard(project, cardWidth);
                projectsFlowPanel.Controls.Add(card);
            }
        }

        private List<ProjectItem> FetchProjectsFromDatabase()
        {
            List<ProjectItem> list = new List<ProjectItem>();

            string query = @"
                SELECT 
                    p.project_id,
                    p.title,
                    ps.name,
                    p.start_date,
                    CONCAT_WS(' ', u.last_name, u.first_name, u.middle_name) AS manager_name,
                    p.image_path,
                    (SELECT COUNT(*) FROM public.tasks t WHERE t.project_id = p.project_id) AS total_tasks,
                    (
                        SELECT MIN(t.due_date - CURRENT_DATE)
                        FROM public.tasks t
                        JOIN public.task_statuses ts ON t.status_id = ts.status_id
                        WHERE t.project_id = p.project_id
                          AND LOWER(ts.name) NOT IN ('завершена', 'выполнена', 'завершен', 'выполнен', 'closed', 'done')
                    ) AS min_days
                FROM public.projects p
                JOIN public.project_statuses ps ON p.status_id = ps.status_id
                JOIN public.users u ON p.manager_id = u.user_id
                ORDER BY p.project_id;";

            try
            {
                using (NpgsqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                    {
                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ProjectItem item = new ProjectItem();
                                item.ProjectId = reader.GetInt32(0);
                                item.Title = reader.GetString(1);
                                item.StatusName = reader.GetString(2);
                                item.StartDate = reader.GetDateTime(3);
                                item.ManagerFullName = reader.GetString(4).Trim();
                                item.ImagePath = reader.IsDBNull(5) ? string.Empty : reader.GetString(5);
                                item.TotalTasksCount = Convert.ToInt32(reader.GetInt64(6));

                                if (reader.IsDBNull(7))
                                {
                                    item.DaysToNearestDeadline = null;
                                }
                                else
                                {
                                    item.DaysToNearestDeadline = reader.GetInt32(7);
                                }

                                list.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки проектов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return list;
        }

        private Panel CreateProjectCard(ProjectItem project, int cardWidth)
        {
            bool isLowTasks = project.TotalTasksCount <= 3;
            Color cardBackColor = isLowTasks ? Color.FromArgb(255, 128, 128) : Color.FromArgb(244, 238, 255);

            Panel cardPanel = new Panel();
            cardPanel.Size = new Size(cardWidth, 115);
            cardPanel.BackColor = cardBackColor;
            cardPanel.BorderStyle = BorderStyle.FixedSingle;
            cardPanel.Margin = new Padding(0, 0, 0, 12);

            PictureBox projectPictureBox = new PictureBox();
            projectPictureBox.Location = new Point(12, 12);
            projectPictureBox.Size = new Size(90, 90);
            projectPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            projectPictureBox.BackColor = Color.White;
            projectPictureBox.Image = LoadProjectImage(project.ImagePath);

            int rightBlockWidth = 300;
            int rightBlockX = cardWidth - rightBlockWidth - 15;
            int centerBlockWidth = rightBlockX - 125;

            Label headerLabel = new Label();
            headerLabel.Location = new Point(115, 12);
            headerLabel.Size = new Size(centerBlockWidth, 28);
            headerLabel.Font = new Font("Calibri", 13F, FontStyle.Bold);
            headerLabel.Text = $"{project.Title} | {project.StatusName}";

            Label managerLabel = new Label();
            managerLabel.Location = new Point(115, 45);
            managerLabel.Size = new Size(centerBlockWidth, 24);
            managerLabel.Font = new Font("Calibri", 11F, FontStyle.Regular);
            managerLabel.Text = $"Менеджер: {project.ManagerFullName}";

            Label startDateLabel = new Label();
            startDateLabel.Location = new Point(115, 73);
            startDateLabel.Size = new Size(centerBlockWidth, 24);
            startDateLabel.Font = new Font("Calibri", 11F, FontStyle.Regular);
            startDateLabel.Text = $"Дата начала: {project.StartDate:dd.MM.yyyy}";

            string deadlineValue = project.DaysToNearestDeadline.HasValue
                ? project.DaysToNearestDeadline.Value.ToString()
                : "–";

            Label deadlineLabel = new Label();
            deadlineLabel.Location = new Point(rightBlockX, 22);
            deadlineLabel.Size = new Size(rightBlockWidth, 30);
            deadlineLabel.Font = new Font("Calibri", 11F, FontStyle.Regular);
            deadlineLabel.TextAlign = ContentAlignment.MiddleRight;
            deadlineLabel.Text = $"Дней до ближайшего дедлайна: {deadlineValue}";

            string tasksCountWord = project.TotalTasksCount > 3 ? "много" : "мало";

            Label tasksCountLabel = new Label();
            tasksCountLabel.Location = new Point(rightBlockX, 62);
            tasksCountLabel.Size = new Size(rightBlockWidth, 30);
            tasksCountLabel.Font = new Font("Calibri", 11F, FontStyle.Bold);
            tasksCountLabel.TextAlign = ContentAlignment.MiddleRight;
            tasksCountLabel.Text = $"Задач: {tasksCountWord}";

            cardPanel.Controls.Add(projectPictureBox);
            cardPanel.Controls.Add(headerLabel);
            cardPanel.Controls.Add(managerLabel);
            cardPanel.Controls.Add(startDateLabel);
            cardPanel.Controls.Add(deadlineLabel);
            cardPanel.Controls.Add(tasksCountLabel);

            return cardPanel;
        }

        private Image LoadProjectImage(string imageName)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string placeholderPath = Path.Combine(baseDir, "Images", "picture.png");

            if (!string.IsNullOrWhiteSpace(imageName))
            {
                string fileNameOnly = Path.GetFileName(imageName);
                string fullImagePath = Path.Combine(baseDir, "Images", fileNameOnly);

                if (File.Exists(fullImagePath))
                {
                    return Image.FromFile(fullImagePath);
                }
            }

            if (File.Exists(placeholderPath))
            {
                return Image.FromFile(placeholderPath);
            }

            return null;
        }
    }
}
