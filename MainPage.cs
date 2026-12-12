using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.Json;
using Wisej.Web;

namespace ArticleStudySystem.Frontend;

public class MainPage : Page
{
    private readonly Color ink = Color.FromArgb(233, 221, 240);
    private readonly Color teal = Color.FromArgb(139, 61, 173);
    private readonly Color pale = Color.FromArgb(33, 26, 43);
    private readonly Panel sidebar = new();
    private readonly Panel content = new();
    private readonly Label pageTitle = new();
    private readonly Label userLabel = new();
    private PictureBox? headerAvatar;
    private readonly DataGridView grid = new();
    private readonly TextBox searchBox = new();
    private readonly List<Button> navButtons = new();
    private readonly List<UserItem> users = new();
    private readonly ComboBox categoryBox = new();
    private readonly ComboBox statusBox = new();
    private readonly ComboBox yearBox = new();
    private readonly List<Article> articles = new();
    private readonly List<Share> shares = new();
    private readonly List<ReadingItem> reading = new();
    private readonly List<SummaryItem> summaries = new();
    private readonly List<NoteItem> notes = new();
    private readonly List<CommentItem> comments = new();
    private readonly List<FeedbackItem> feedback = new();
    private readonly List<NotificationItem> notifications = new();
    private readonly List<string> categories = new();
    private string currentPage = "مقالات عمومی";
    private string currentRole = "مهمان";
    private int currentUserId = 0;
    private string currentUserName = "مهمان";
    private string currentUserEmail = "";
    private int selectedArticleId = 101;

    public MainPage()
    {
        LoadMockData();
        BuildShell();
        RefreshNavigation();
        ShowArticles(false);
    }

    private void LoadMockData()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "mock-data.json");
        if (!File.Exists(path)) path = Path.Combine(Environment.CurrentDirectory, "Data", "mock-data.json");
        if (!File.Exists(path)) return;
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var data = doc.RootElement;
        if (data.TryGetProperty("users", out var userArray)) 
            foreach (var x in userArray.EnumerateArray()) 
                users.Add(new UserItem 
                { 
                    Id = x.GetProperty("id").GetInt32(), 
                    Name = x.GetProperty("name").GetString() ?? "", 
                    Email = x.GetProperty("email").GetString() ?? "", 
                    Role = x.GetProperty("role").GetString() ?? "پژوهشگر", 
                    Password = x.TryGetProperty("password", out var pw) ? 
                    pw.GetString() ?? "" : "", 
                    ImagePath = x.TryGetProperty("imagePath", out var ip) ? ip.GetString() ?? "" : "" 
                });
        foreach (var x in data.GetProperty("articles").EnumerateArray())
            articles.Add(new Article
            {
                Id = x.GetProperty("id").GetInt32(),
                Title = x.GetProperty("title").GetString() ?? "",
                Authors = x.GetProperty("authors").GetString() ?? "",
                Year = x.GetProperty("year").GetInt32(),
                Category = x.GetProperty("category").GetString() ?? "",
                Visibility = x.GetProperty("visibility").GetString() ?? "خصوصی",
                Status = x.GetProperty("status").GetString() ?? "Active",
                OwnerId = x.GetProperty("ownerId").GetInt32(),
                Doi = x.GetProperty("doi").GetString() ?? "",
                File = x.GetProperty("file").GetString() ?? "",
                CreatedAt = x.TryGetProperty("createdAt", out var created) ? created.GetString() ?? "" : ""
            });
        foreach (var x in data.GetProperty("categories").EnumerateArray()) 
            categories.Add(x.GetString() ?? "");
        foreach (var x in data.GetProperty("shares").EnumerateArray())
            shares.Add(new Share
            {
                Id = x.GetProperty("id").GetInt32(),
                ArticleId = x.GetProperty("articleId").GetInt32(),
                From = x.GetProperty("from").GetString() ?? "",
                To = x.GetProperty("to").GetString() ?? "",
                Level = x.GetProperty("level").GetString() ?? "Read",
                Status = x.GetProperty("status").GetString() ?? "Active",
                SharedSummaryTitles = x.TryGetProperty("sharedSummaryTitles", out var sst) ? sst.GetString() ?? "" : ""
            });
        foreach (var x in data.GetProperty("readingList").EnumerateArray())
            reading.Add(new ReadingItem 
            { 
                ArticleId = x.GetProperty("articleId").GetInt32(), 
                UserId = x.TryGetProperty("userId", out var rid) ? rid.GetInt32() : 1, 
                Title = x.GetProperty("title").GetString() ?? "", 
                State = x.GetProperty("state").GetString() ?? "ToRead" 
            });
        foreach (var x in data.GetProperty("summaries").EnumerateArray())
            summaries.Add(new SummaryItem 
            { 
                ArticleId = x.GetProperty("articleId").GetInt32(), 
                Title = x.GetProperty("title").GetString() ?? "", 
                Text = x.GetProperty("text").GetString() ?? "", 
                Shared = x.GetProperty("shared").GetBoolean(), 
                OwnerId = x.TryGetProperty("ownerId", out var so) ? so.GetInt32() : 1 
            });
        foreach (var x in data.GetProperty("notes").EnumerateArray())
            notes.Add(new NoteItem 
            { 
                ArticleId = x.GetProperty("articleId").GetInt32(), 
                OwnerId = x.TryGetProperty("ownerId", out var no) ? no.GetInt32() : 1, 
                Text = x.GetProperty("text").GetString() ?? "" 
            });
        foreach (var x in data.GetProperty("comments").EnumerateArray())
            comments.Add(new CommentItem 
            { 
                ArticleId = x.GetProperty("articleId").GetInt32(), 
                Author = x.GetProperty("author").GetString() ?? "", 
                Text = x.GetProperty("text").GetString() ?? "", 
                Date = x.GetProperty("date").GetString() ?? "" 
            });
        foreach (var x in data.GetProperty("feedback").EnumerateArray())
            feedback.Add(new FeedbackItem 
            { 
                ArticleId = x.GetProperty("articleId").GetInt32(), 
                UserId = x.TryGetProperty("userId", out var fu) ? fu.GetInt32() : 1, 
                Section = x.GetProperty("section").GetString() ?? "", 
                Score = x.GetProperty("score").GetInt32(), 
                Text = x.GetProperty("text").GetString() ?? "" 
            });
        if (data.TryGetProperty("notifications", out var notificationArray))
        {
            foreach (var x in notificationArray.EnumerateArray())
            {
                notifications.Add(new NotificationItem
                {
                    Title = x.TryGetProperty("title", out var title)
                        ? title.GetString() ?? ""
                        : "",

                    Text = x.TryGetProperty("text", out var text)
                        ? text.GetString() ?? ""
                        : "",

                    Read = x.TryGetProperty("read", out var read)
                        && read.ValueKind == JsonValueKind.True,

                    RecipientEmail = x.TryGetProperty("recipientEmail", out var recipient)
                        ? recipient.GetString() ?? ""
                        : ""
                });
            }
        }
        /*foreach (var x in data.GetProperty("notifications").EnumerateArray())
            notifications.Add(new NotificationItem 
            { 
                Title = x.GetProperty("title").GetString() ?? "", 
                Text = x.GetProperty("text").GetString() ?? "", 
                Read = x.GetProperty("read").GetBoolean() 
            });*/
    }


    private void BuildShell()
    {
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        BackColor = Color.FromArgb(21, 18, 27);
        Width = 1440;
        Height = 900;

        sidebar.Dock = DockStyle.Right;
        sidebar.Width = 245;
        sidebar.BackColor = Color.FromArgb(21, 18, 27);
        sidebar.Padding = new Padding(8);

        content.Dock = DockStyle.Fill;
        content.BackColor = Color.FromArgb(21, 18, 27);
        content.Padding = new Padding(24);

        Controls.Add(content);
        Controls.Add(sidebar);

        var brand = MakeLabel("پژوهانه", 22, Color.White, true);
        brand.SetBounds(8, 12, 215, 48);
        brand.TextAlign = ContentAlignment.MiddleCenter;
        sidebar.Controls.Add(brand);

        var sub = MakeLabel(
            "سامانه مطالعه، خلاصه‌نویسی و ارزیابی مقالات",
            9,
            Color.FromArgb(205, 175, 220));

        sub.SetBounds(8, 62, 215, 42);
        sub.TextAlign = ContentAlignment.MiddleCenter;
        sidebar.Controls.Add(sub);

        _nav = new FlowLayoutPanel
        {
            Left = 8,
            Top = 112,
            Width = 215,
            Height = 740,
            Anchor = AnchorStyles.Top |
                     AnchorStyles.Bottom |
                     AnchorStyles.Left |
                     AnchorStyles.Right,
            FlowDirection = FlowDirection.TopDown,
            AutoScroll = true,
            AutoScrollMinSize = new Size(280, 0),
            WrapContents = false,
            Padding = new Padding(0, 6, 0, 0),
            BackColor = Color.FromArgb(21, 18, 27)
        };

        sidebar.Controls.Add(_nav);
        _nav.BringToFront();

        var top = new Panel
        {
            Dock = DockStyle.Top,
            Height = 66,
            BackColor = Color.FromArgb(33, 26, 43),
            Padding = new Padding(8)
        };

        content.Controls.Add(top);

        pageTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        pageTitle.ForeColor = Color.FromArgb(233, 221, 240);
        pageTitle.Dock = DockStyle.Right;
        pageTitle.Width = 450;
        pageTitle.TextAlign = ContentAlignment.MiddleRight;
        pageTitle.Visible = top.ClientSize.Width >= 1000;
        top.Controls.Add(pageTitle);
        top.Resize += (_, __) =>
        {
            bool showTitle = top.ClientSize.Width >= 1000;

            pageTitle.Visible = showTitle;
        };

        headerAvatar = new PictureBox
        {
            Dock = DockStyle.Left,
            Width = 42,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(53, 38, 64)
        };

        headerAvatar.Image = CreateCircularAvatar("");
        top.Controls.Add(headerAvatar);

        userLabel.Text = "مهمان";
        userLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        userLabel.ForeColor = Color.FromArgb(192, 106, 224);
        userLabel.Dock = DockStyle.Left;
        userLabel.Width = 190;
        userLabel.TextAlign = ContentAlignment.MiddleCenter;
        top.Controls.Add(userLabel);

        var auth = MakeButton(
            "ورود / ثبت‌نام",
            () => Navigate("ورود و ثبت‌نام"));

        auth.Dock = DockStyle.Left;
        auth.Width = 145;
        top.Controls.Add(auth);

        // دکمه باز و بسته کردن منو
        var menuToggle = new Button
        {
            Text = "☰",
            Width = 48,
            Height = 42,
            Dock = DockStyle.Left,
            BackColor = Color.FromArgb(91, 63, 125),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        menuToggle.Click += (_, __) =>
        {
            sidebar.Visible = !sidebar.Visible;
        };

        top.Controls.Add(menuToggle);
        top.Resize += (_, __) =>
        {
            int width = top.ClientSize.Width;

            if (width < 700)
            {
                pageTitle.Width = Math.Max(100, width - 260);

                userLabel.Visible = false;
                headerAvatar.Visible = false;

                auth.Width = 110;
            }
            else
            {
                pageTitle.Width = 450;

                userLabel.Visible = true;
                headerAvatar.Visible = true;

                auth.Width = 145;
            }
        };
    }

    private FlowLayoutPanel? _nav;
    private void RefreshNavigation()
    {
        if (_nav == null) return;
        _nav.Controls.Clear(); navButtons.Clear();
        AddNav(_nav, "مقالات عمومی");
        if (currentRole == "مهمان") 
            AddNav(_nav, "فهرست مطالعه");
        if (currentRole != "مهمان")
        {
            AddNav(_nav, "داشبورد"); 
            AddNav(_nav, "مقالات من"); 
            AddNav(_nav, "فهرست مطالعه"); 
            AddNav(_nav, "خلاصه‌ها و یادداشت‌ها"); 
            AddNav(_nav, "مقالات اشتراکی"); 
            AddNav(_nav, "نظرات من"); 
            AddNav(_nav, "اعلان‌ها"); 
            AddNav(_nav, "پروفایل");
        }
        if (currentRole == "ادمین") 
        { 
            AddNav(_nav, "مدیریت سامانه"); 
            AddNav(_nav, "گزارش‌های مدیریتی"); 
            AddNav(_nav, "مدیریت کاربران و دسته‌ها"); 
        }
        if (currentRole != "مهمان") 
            AddNav(_nav, "خروج از حساب");
    }
    private void AddNav(FlowLayoutPanel nav, string text)
    {
        var b = new Button
        {
            Text = text,
            Width = 280,
            Height = 46,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(38, 29, 49),
            ForeColor = Color.FromArgb(245, 239, 250),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Margin = new Padding(0, 4, 0, 4),
            Cursor = Cursors.Hand
        };
        b.Click += (_, __) => Navigate(text);
        nav.Controls.Add(b);
        navButtons.Add(b);
    }
    private bool CanOpen(string page)
    {
        bool signed = currentUserId > 0;
        if (page == "ورود و ثبت‌نام" || page == "مقالات عمومی" || page == "جزئیات مقاله") return true;
        if (page == "خروج از حساب") return signed;
        if (!signed) 
        { 
            MessageBox.Show("برای استفاده از این بخش ابتدا وارد حساب پژوهشگر شوید.", "نیاز به ورود"); 
            Navigate("ورود و ثبت‌نام"); 
            return false; 
        }
        if ((page == "مدیریت سامانه" || page == "گزارش‌های مدیریتی" || page == "مدیریت کاربران و دسته‌ها") && currentRole != "ادمین") 
        { 
            MessageBox.Show("دسترسی به این بخش فقط برای ادمین مجاز است."); 
            return false; 
        }
        return true;
    }
    private void Navigate(string page)
    {
        if (page == "خروج از حساب") 
        { 
            currentUserId = 0; 
            currentRole = "مهمان"; 
            currentUserName = "مهمان"; 
            currentUserEmail = ""; 
            userLabel.Text = "مهمان"; 
            if (headerAvatar != null) headerAvatar.Image = null; RefreshNavigation(); Navigate("مقالات عمومی"); return; }
        if (!CanOpen(page)) return;
        currentPage = page;
        switch (page)
        {
            case "ورود و ثبت‌نام": ShowAuth(); break;
            case "داشبورد": ShowDashboard(); break;
            case "مقالات عمومی": ShowArticles(false); break;
            case "مقالات من": ShowArticles(true); break;
            case "جزئیات مقاله": ShowArticleDetails(); break;
            case "فهرست مطالعه": ShowReadingList(); break;
            case "خلاصه‌ها و یادداشت‌ها": ShowNotes(); break;
            case "مقالات اشتراکی": ShowShares(); break;
            case "نظرات من": ShowMyComments(); break;
            case "اعلان‌ها": ShowNotifications(); break;
            case "پروفایل": ShowProfile(); break;
            case "مدیریت سامانه": ShowAdmin(); break;
            case "گزارش‌های مدیریتی": ShowReports(); break;
            case "مدیریت کاربران و دسته‌ها": ShowUsersCategories(); break;
            default: ShowArticles(false); break;
        }
    }

    private void ResetContent(string title)
    {
        foreach (Control c in content.Controls.Cast<Control>().Where(x => x.Dock != DockStyle.Top).ToList()) 
            content.Controls.Remove(c);
        pageTitle.Text = title;
        var body = new Panel 
        { 
            Dock = DockStyle.Fill, 
            Padding = new Padding(0, 20, 0, 0), 
            BackColor = Color.FromArgb(21, 18, 27), 
            AutoScroll = true 
        };
        content.Controls.Add(body);
        body.BringToFront();
        _body = body;
    }
    private Panel? _body;

    private Label MakeLabel(string text, int size = 10, Color? color = null, bool bold = false)
    {
        return new Label { Text = text, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), ForeColor = color ?? ink, AutoSize = true, TextAlign = ContentAlignment.MiddleRight };
    }
    private Button MakeButton(string text, Action action, bool primary = true)
    {
        var b = new Button { Text = text, Width = 132, Height = 38, BackColor = primary ? teal : Color.FromArgb(53, 38, 64), ForeColor = Color.FromArgb(233, 221, 240), Font = new Font("Segoe UI", 9, FontStyle.Bold), Margin = new Padding(5) };
        b.Click += (_, __) => action(); return b;
    }
    private void AddText(Panel p, string text, int top, int left = 20, int width = 850, int height = 34, int size = 11, bool bold = false)
    {
        var l = MakeLabel(text, size, ink, bold); l.SetBounds(left, top, width, height); p.Controls.Add(l);
    }
    private void AddCard(Panel p, string title, string value, int x, int y)
    {
        var card = new Panel { Left = x, Top = y, Width = 205, Height = 105, BackColor = Color.FromArgb(33, 26, 43), BorderStyle = BorderStyle.Solid, Padding = new Padding(12) };
        var t = MakeLabel(title, 10, Color.FromArgb(205, 190, 215)); 
        t.SetBounds(12, 10, 175, 25);
        var v = MakeLabel(value, 22, teal, true); 
        v.SetBounds(12, 42, 175, 42);
        card.Controls.Add(t); card.Controls.Add(v); 
        p.Controls.Add(card);
    }
    private void ShowDashboard()
    {
        ResetContent("داشبورد");
        if (_body == null) return;
        AddText(_body, "نمای کلی فعالیت‌های سامانه و دسترسی سریع به بخش‌های اصلی", 10, 20, 900, 35, 11);
        AddCard(_body, "مقالات ثبت‌شده", articles.Count.ToString(), 20, 65);
        AddCard(_body, "اشتراک‌های فعال", shares.Count(x => x.Status == "Active").ToString(), 245, 65);
        AddCard(_body, "مقالات در حال مطالعه", reading.Count(x => x.UserId == currentUserId && x.State == "Reading").ToString(), 470, 65);
        AddCard(_body, "اعلان‌های خوانده‌نشده", notifications.Count(x => !x.Read && (string.IsNullOrWhiteSpace(x.RecipientEmail) || x.RecipientEmail == currentUserEmail)).ToString(), 695, 65);
        var actions = new FlowLayoutPanel { Left = 20, Top = 205, Width = 900, Height = 60, FlowDirection = FlowDirection.LeftToRight, WrapContents = true };
        actions.Controls.Add(MakeButton("مشاهده مقالات", () => Navigate("مقالات عمومی")));
        actions.Controls.Add(MakeButton("ثبت مقاله جدید", () => ShowArticleForm(null)));
        actions.Controls.Add(MakeButton("فهرست مطالعه", () => Navigate("فهرست مطالعه"), false));
        actions.Controls.Add(MakeButton("اعلان‌ها", () => Navigate("اعلان‌ها"), false));
        _body.Controls.Add(actions);
        AddText(_body, "آخرین مقالات نمونه", 285, 20, 900, 30, 13, true);
        ShowGrid(_body, articles.Where(a => a.Status == "Active").ToList(), 325);
    }

    private void ShowArticles(bool mine)
    {
        ResetContent(mine ? "مقالات من" : "مقالات عمومی");
        if (_body == null) return;

        AddText(
            _body,
            mine ? "مدیریت مقاله‌های ثبت‌شده توسط شما" : "جستجو و مشاهده مقاله‌های عمومی",
            10, 20, 900, 30, 11
        );

        searchBox.Text = "";
        searchBox.SetBounds(20, 50, 300, 34);
        _body.Controls.Add(searchBox);

        categoryBox.Items.Clear();
        categoryBox.Items.Add("همه دسته‌ها");
        categoryBox.Items.AddRange(categories.Cast<object>().ToArray());
        categoryBox.SelectedIndex = 0;
        categoryBox.SetBounds(335, 50, 180, 34);
        _body.Controls.Add(categoryBox);

        statusBox.Items.Clear();

        if (mine)
        {
            statusBox.Items.AddRange(new object[]
            {
            "همه وضعیت‌ها",
            "Active",
            "Suspended",
            "Archived"
            });
        }
        else
        {
            statusBox.Items.AddRange(new object[]
            {
            "همه وضعیت‌ها",
            "Active"
            });
        }

        statusBox.SelectedIndex = 0;
        statusBox.SetBounds(530, 50, 150, 34);
        _body.Controls.Add(statusBox);

        yearBox.Items.Clear();
        yearBox.Items.Add("همه سال‌ها");

        foreach (var yr in articles.Select(a => a.Year).Distinct().OrderByDescending(x => x))
            yearBox.Items.Add(yr.ToString());

        yearBox.SelectedIndex = 0;
        yearBox.SetBounds(695, 50, 120, 34);
        _body.Controls.Add(yearBox);

        var filter = MakeButton("اعمال فیلتر", () => RefreshArticleGrid(mine), true);
        filter.SetBounds(825, 48, 120, 38);
        _body.Controls.Add(filter);

        if (mine && currentRole != "مهمان")
        {
            var add = MakeButton("＋ ثبت مقاله", () => ShowArticleForm(null));
            add.SetBounds(950, 48, 140, 38);
            _body.Controls.Add(add);
        }

        var holder = new Panel
        {
            Left = 20,
            Top = 105,
            Width = 980,
            Height = 540,
            Anchor = AnchorStyles.Top | AnchorStyles.Left |
                     AnchorStyles.Right | AnchorStyles.Bottom
        };

        _body.Controls.Add(holder);

        ConfigureGrid();
        holder.Controls.Add(grid);
        grid.Dock = DockStyle.Fill;

        RefreshArticleGrid(mine);
    }
    private void RefreshArticleGrid(bool mine)
    {
        IEnumerable<Article> q;

        if (mine)
        {
            // نمایش تمام مقالات متعلق به کاربر، حتی مقالات بایگانی‌شده
            q = articles.Where(a => a.OwnerId == currentUserId);
        }
        else
        {
            // نمایش فقط مقالات عمومی و فعال
            q = articles.Where(a =>
                a.Visibility == "عمومی" &&
                a.Status == "Active");
        }

        if (!string.IsNullOrWhiteSpace(searchBox.Text))
        {
            string search = searchBox.Text.Trim();

            q = q.Where(a =>
                a.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                a.Authors.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (categoryBox.SelectedIndex > 0)
        {
            string selectedCategory = categoryBox.SelectedItem?.ToString() ?? "";
            q = q.Where(a => a.Category == selectedCategory);
        }

        if (statusBox.SelectedIndex > 0)
        {
            string selectedStatus = statusBox.SelectedItem?.ToString() ?? "";
            q = q.Where(a => a.Status == selectedStatus);
        }

        if (yearBox.SelectedIndex > 0 &&
            int.TryParse(yearBox.SelectedItem?.ToString(), out var selectedYear))
        {
            q = q.Where(a => a.Year == selectedYear);
        }

        BindArticles(q.ToList());
    }
    private void ConfigureGrid()
    {
        grid.Columns.Clear(); 
        grid.AutoGenerateColumns = false; 
        grid.ReadOnly = true; 
        grid.AllowUserToAddRows = false; 
        grid.RowHeadersVisible = false; 
        grid.BackColor = Color.FromArgb(33, 26, 43); 
        grid.DefaultCellStyle.BackColor = Color.FromArgb(33, 26, 43); 
        grid.DefaultCellStyle.ForeColor = Color.FromArgb(233, 221, 240); 
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(53, 38, 64); 
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "شناسه", DataPropertyName = "Id", Width = 65 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "عنوان مقاله", DataPropertyName = "Title", Width = 300 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "نویسندگان", DataPropertyName = "Authors", Width = 170 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "سال", DataPropertyName = "Year", Width = 70 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "دسته‌بندی", DataPropertyName = "Category", Width = 150 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "وضعیت دسترسی", DataPropertyName = "Visibility", Width = 110 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "وضعیت", DataPropertyName = "Status", Width = 90 });
        grid.SelectionChanged += (_, __) => { if (grid.CurrentRow?.DataBoundItem is Article a) selectedArticleId = a.Id; };
        grid.CellDoubleClick += (_, __) => Navigate("جزئیات مقاله");
    }
    private void BindArticles(List<Article> data)
    {
        ConfigureGrid(); grid.DataSource = data;
    }
    private void ShowGrid(Panel p, List<Article> data, int top)
    {
        var g = new DataGridView { Left = 20, Top = top, Width = 980, Height = 280, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoGenerateColumns = true, DataSource = data, BackColor = Color.FromArgb(33, 26, 43) }; 
        g.DefaultCellStyle.BackColor = Color.FromArgb(33, 26, 43); 
        g.DefaultCellStyle.ForeColor = Color.FromArgb(233, 221, 240); 
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(53, 38, 64); 
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        p.Controls.Add(g);
    }


    private void ShowArticleDetails()
    {
        ResetContent("جزئیات مقاله");

        if (_body == null)
            return;

        var a = articles.FirstOrDefault(x => x.Id == selectedArticleId)
                ?? articles.FirstOrDefault();

        if (a == null)
        {
            AddText(_body, "مقاله‌ای برای نمایش وجود ندارد.", 20);
            return;
        }

        // بررسی وضعیت و مالکیت مقاله
        bool owner = currentUserId > 0 &&
                     a.OwnerId == currentUserId;

        if (a.Status == "Archived" ||
            (a.Status == "Suspended" && !owner))
        {
            AddText(_body, "این مقاله در حال حاضر در دسترس نیست.", 20);
            return;
        }

        // بررسی دسترسی اشتراکی
        bool sharedAccess = currentUserId > 0 &&
            shares.Any(x =>
                x.ArticleId == a.Id &&
                x.To.Equals(
                    currentUserEmail,
                    StringComparison.OrdinalIgnoreCase) &&
                x.Status == "Active");

        // بررسی دسترسی به مقاله خصوصی
        if (a.Visibility == "خصوصی" && !owner && !sharedAccess)
        {
            AddText(
                _body,
                "این مقاله خصوصی است و دسترسی شما به آن مجاز نیست.",
                20);
            return;
        }

        // بررسی امکان ویرایش
        bool canEdit = owner ||
            shares.Any(sh =>
                sh.ArticleId == a.Id &&
                sh.To.Equals(
                    currentUserEmail,
                    StringComparison.OrdinalIgnoreCase) &&
                sh.Status == "Active" &&
                sh.Level == "Edit");

        // کاربران واردشده‌ای که به مقاله دسترسی دارند
        bool canComment = currentUserId > 0 &&
                          (owner ||
                           a.Visibility == "عمومی" ||
                           sharedAccess);

        // نمایش اطلاعات مقاله
        AddText(
            _body,
            a.Title,
            15, 20, 900, 40, 16, true);

        AddText(
            _body,
            $"نویسندگان: {a.Authors}     |     سال انتشار: {a.Year}     |     دسته: {a.Category}",
            65);

        AddText(
            _body,
            $"وضعیت: {a.Status}     |     دسترسی: {a.Visibility}     |     DOI: {(string.IsNullOrWhiteSpace(a.Doi) ? "ثبت نشده" : a.Doi)}",
            100);

        AddText(
            _body,
            $"فایل مقاله: {(string.IsNullOrWhiteSpace(a.File) ? "فایلی بارگذاری نشده است" : a.File)}",
            135);

        // ردیف دکمه‌ها
        var row = new FlowLayoutPanel
        {
            Left = 15,
            Top = 180,
            Width = _body.ClientSize.Width - 30,
            Height = 105,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoScroll = false
        };

        // افزودن به فهرست مطالعه
        row.Controls.Add(MakeButton("افزودن به مطالعه", () =>
        {
            if (currentRole == "مهمان")
            {
                Navigate("ورود و ثبت‌نام");
                return;
            }

            if (!reading.Any(x =>
                x.ArticleId == a.Id &&
                x.UserId == currentUserId))
            {
                reading.Add(new ReadingItem
                {
                    ArticleId = a.Id,
                    UserId = currentUserId,
                    Title = a.Title,
                    State = "ToRead"
                });

                MessageBox.Show("مقاله به فهرست مطالعه اضافه شد.");
            }
            else
            {
                MessageBox.Show("این مقاله قبلاً به فهرست مطالعه اضافه شده است.");
            }
        }));

        // دریافت فایل مقاله
        if (!string.IsNullOrWhiteSpace(a.File))
        {
            row.Controls.Add(MakeButton("دریافت فایل", () =>
            {
                if (a.File.StartsWith("uploads/"))
                {
                    var fullPath = Application.MapPath(a.File);

                    if (File.Exists(fullPath))
                    {
                        Application.DownloadAndOpen(
                            "_blank",
                            fullPath,
                            Path.GetFileName(fullPath));
                    }
                    else
                    {
                        MessageBox.Show("فایل روی مسیر پروژه پیدا نشد.");
                    }
                }
                else
                {
                    MessageBox.Show(
                        "برای این رکورد نمونه، فایل واقعی بارگذاری نشده است.");
                }
            }, false));
        }

        // ثبت نظر و بازخورد برای کاربران مجاز
        if (canComment)
        {
            row.Controls.Add(MakeButton(
                "ثبت نظر",
                () => ShowCommentForm(a),
                false));

            row.Controls.Add(MakeButton(
                "ثبت بازخورد",
                () => ShowFeedbackForm(a),
                false));
        }

        // ویرایش مقاله توسط مالک یا گیرنده دارای دسترسی Edit
        if (canEdit)
        {
            row.Controls.Add(MakeButton(
                "ویرایش مقاله",
                () => ShowArticleForm(a),
                false));
        }

        // عملیات مخصوص مالک مقاله
        if (owner)
        {
            row.Controls.Add(MakeButton(
                "اشتراک‌گذاری مقاله",
                () => ShowShareForm(a),
                false));

            // بایگانی فقط برای مقاله فعال
            if (a.Status == "Active")
            {
                row.Controls.Add(MakeButton(
                    "بایگانی مقاله",
                    () => ArchiveArticle(a),
                    false));
            }
        }

        _body.Controls.Add(row);

        // تعیین خلاصه‌های قابل مشاهده
        var permittedSummaries = summaries
            .Where(sm =>
                sm.ArticleId == a.Id &&
                (
                    // مالک فقط خلاصه‌های متعلق به خودش را می‌بیند
                    (owner && sm.OwnerId == currentUserId)

                    ||

                    // گیرنده فقط خلاصه‌های انتخاب‌شده توسط مالک را می‌بیند
                    shares.Any(sh =>
                        sh.ArticleId == a.Id &&
                        sh.To.Equals(
                            currentUserEmail,
                            StringComparison.OrdinalIgnoreCase) &&
                        sh.Status == "Active" &&
                        !string.IsNullOrWhiteSpace(sh.SharedSummaryTitles) &&
                        sh.SharedSummaryTitles
                            .Split('|', StringSplitOptions.RemoveEmptyEntries)
                            .Contains(sm.Title) &&
                        sm.OwnerId == a.OwnerId
                    )
                )
            )
            .ToList();

        int sectionY = 305;

        if (permittedSummaries.Count > 0)
        {
            AddText(
                _body,
                "خلاصه‌های در دسترس",
                sectionY, 20, 900, 30, 13, true);

            sectionY += 38;

            foreach (var sm in permittedSummaries)
            {
                AddText(
                    _body,
                    sm.Title,
                    sectionY, 25, 900, 24, 11, true);

                sectionY += 26;

                AddText(
                    _body,
                    sm.Text,
                    sectionY, 25, 900, 58, 10);

                sectionY += 68;
            }
        }

        // نمایش نظرهای ثبت‌شده
        sectionY += 8;

        AddText(
            _body,
            "نظرهای ثبت‌شده",
            sectionY, 20, 900, 30, 13, true);

        sectionY += 38;

        var articleComments = comments
            .Where(x => x.ArticleId == a.Id)
            .ToList();

        if (articleComments.Count == 0)
        {
            AddText(
                _body,
                "هنوز نظری برای این مقاله ثبت نشده است.",
                sectionY, 25, 900, 28, 10);

            sectionY += 34;
        }
        else
        {
            foreach (var c in articleComments)
            {
                AddText(
                    _body,
                    $"{c.Author} ـ {c.Date}: {c.Text}",
                    sectionY, 25, 900, 48, 10);

                sectionY += 52;
            }
        }

        // نمایش بازخوردهای ساختاریافته
        sectionY += 8;

        AddText(
            _body,
            "بازخوردهای ساختاریافته",
            sectionY, 20, 900, 30, 13, true);

        sectionY += 38;

        var articleFeedback = feedback
            .Where(x => x.ArticleId == a.Id)
            .ToList();

        if (articleFeedback.Count == 0)
        {
            AddText(
                _body,
                "هنوز بازخوردی برای این مقاله ثبت نشده است.",
                sectionY, 25, 900, 28, 10);
        }
        else
        {
            foreach (var fb in articleFeedback)
            {
                AddText(
                    _body,
                    $"{fb.Section} | امتیاز {fb.Score}/5: {fb.Text}",
                    sectionY, 25, 900, 48, 10);

                sectionY += 52;
            }
        }
    }


    private bool CanEditArticle(Article article) => article.OwnerId == currentUserId || shares.Any(sh => sh.ArticleId == article.Id && sh.To == currentUserEmail && sh.Status == "Active" && sh.Level == "Edit");

    private void ShowArticleForm(Article? article)
    {
        if (currentUserId <= 0 ||
            (article != null && !CanEditArticle(article)))
        {
            MessageBox.Show("برای ویرایش این مقاله به مالکیت یا سطح دسترسی Edit نیاز دارید.");
            return;
        }

        // رنگ‌بندی فرم
        Color formBack = Color.FromArgb(35, 38, 48);
        Color inputBack = Color.FromArgb(55, 59, 72);
        Color textColor = Color.FromArgb(240, 240, 245);
        Color mutedColor = Color.FromArgb(190, 195, 205);

        // کنترل‌های ورودی
        var title = new TextBox
        {
            Text = article?.Title ?? "",
            Width = 420,
            Height = 32
        };

        var authors = new TextBox
        {
            Text = article?.Authors ?? "",
            Width = 420,
            Height = 32
        };

        var year = new TextBox
        {
            Text = (article?.Year ?? 1405).ToString(),
            Width = 150,
            Height = 32
        };

        var cat = new ComboBox
        {
            Width = 240,
            Height = 32
        };

        cat.Items.AddRange(categories.Cast<object>().ToArray());

        if (article != null)
            cat.SelectedItem = article.Category;
        else if (cat.Items.Count > 0)
            cat.SelectedIndex = 0;

        var vis = new ComboBox
        {
            Width = 180,
            Height = 32
        };

        vis.Items.AddRange(new object[] { "خصوصی", "عمومی" });
        vis.SelectedItem = article?.Visibility ?? "خصوصی";

        var doi = new TextBox
        {
            Text = article?.Doi ?? "",
            Width = 320,
            Height = 32
        };

        // تنظیم رنگ ورودی‌ها
        foreach (var input in new Control[]
        {
        title, authors, year, cat, vis, doi
        })
        {
            input.BackColor = inputBack;
            input.ForeColor = textColor;
            input.Font = new Font("Tahoma", 10);
        }

        // مدیریت فایل مقاله
        string selectedFile = article?.File ?? "";

        var fileLabel = MakeLabel(
            string.IsNullOrWhiteSpace(selectedFile)
                ? "فایلی انتخاب نشده است."
                : "فایل فعلی: " + selectedFile,
            9);

        fileLabel.ForeColor = mutedColor;
        fileLabel.AutoSize = true;

        var fileUpload = new Upload
        {
            Text = "انتخاب فایل PDF یا DOCX",
            AllowedFileTypes = ".pdf,.docx",
            MaxFileSize = 5 * 1024 * 1024,
            Width = 360,
            Height = 42
        };

        fileUpload.Uploading += (_, e) =>
        {
            if (e.FileSizes.Any(size => size > 5 * 1024 * 1024))
            {
                e.Cancel = true;
                MessageBox.Show("حداکثر حجم فایل ۵ مگابایت است.");
            }
        };

        fileUpload.Uploaded += (_, e) =>
        {
            if (e.Files.Count == 0) return;

            var posted = e.Files[0];
            var ext = Path.GetExtension(posted.FileName).ToLowerInvariant();

            if (ext != ".pdf" && ext != ".docx")
            {
                MessageBox.Show("فقط فایل PDF و DOCX مجاز است.");
                return;
            }

            var uploadDir = Application.MapPath("uploads/staging");
            Directory.CreateDirectory(uploadDir);

            var safeName = Guid.NewGuid().ToString("N") + ext;
            selectedFile = Path.Combine(uploadDir, safeName);

            posted.SaveAs(selectedFile);

            fileLabel.Text = "فایل انتخاب‌شده: " +
                             Path.GetFileName(posted.FileName);
        };

        // فرم اصلی
        var form = new Form
        {
            Text = article == null ? "ثبت مقاله جدید" : "ویرایش مقاله",

            Width = 580,
            Height = 560,
            MinimumSize = new Size(480, 420),

            StartPosition = FormStartPosition.CenterScreen,
            RightToLeft = RightToLeft.Yes,

            BackColor = formBack,
            ForeColor = textColor,

            // رنگ نوار عنوان
            HeaderBackColor = Color.FromArgb(91, 63, 125),
            HeaderForeColor = Color.White
        };

        // پنل دارای اسکرول
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(22),
            AutoScroll = true,
            BackColor = formBack,
            ForeColor = textColor
        };

        void AddField(string labelText, Control control)
        {
            var label = MakeLabel(labelText, 10);
            label.ForeColor = textColor;
            label.Width = 450;
            label.Height = 25;

            control.Margin = new Padding(0, 3, 0, 12);

            panel.Controls.Add(label);
            panel.Controls.Add(control);
        }

        AddField("عنوان مقاله", title);
        AddField("نویسندگان", authors);
        AddField("سال انتشار", year);
        AddField("دسته‌بندی", cat);
        AddField("نوع دسترسی", vis);
        AddField("شناسه DOI", doi);

        AddField(
            "فایل مقاله (PDF یا DOCX، حداکثر ۵ مگابایت)",
            fileLabel);

        panel.Controls.Add(fileUpload);

        // دکمه ذخیره
        var saveButton = MakeButton("ذخیره اطلاعات مقاله", () =>
        {
            if (string.IsNullOrWhiteSpace(title.Text) ||
                string.IsNullOrWhiteSpace(authors.Text) ||
                !int.TryParse(year.Text, out var yr) ||
                cat.SelectedItem == null)
            {
                MessageBox.Show(
                    "عنوان، نویسنده، سال معتبر و دسته‌بندی الزامی است.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(doi.Text) &&
                articles.Any(x =>
                    x.Doi == doi.Text &&
                    x.Id != (article?.Id ?? -1)))
            {
                MessageBox.Show("این DOI قبلاً ثبت شده است.");
                return;
            }

            string storedFile = article?.File ?? "";

            if (!string.IsNullOrWhiteSpace(selectedFile) &&
                File.Exists(selectedFile))
            {
                var uploadDir = Application.MapPath("uploads");
                Directory.CreateDirectory(uploadDir);

                var safeName =
                    $"{Guid.NewGuid():N}{Path.GetExtension(selectedFile).ToLowerInvariant()}";

                File.Copy(
                    selectedFile,
                    Path.Combine(uploadDir, safeName),
                    true);

                storedFile = "uploads/" + safeName;
            }

            if (article == null)
            {
                articles.Add(new Article
                {
                    Id = articles.Count == 0
                        ? 1
                        : articles.Max(x => x.Id) + 1,

                    Title = title.Text.Trim(),
                    Authors = authors.Text.Trim(),
                    Year = yr,
                    Category = cat.SelectedItem.ToString()!,
                    Visibility = vis.SelectedItem?.ToString() ?? "خصوصی",
                    Status = "Active",
                    OwnerId = currentUserId,
                    Doi = doi.Text.Trim(),
                    File = storedFile,
                    CreatedAt = DateTime.Now.ToString("yyyy-MM-dd")
                });

                notifications.Add(new NotificationItem
                {
                    Title = "ثبت مقاله جدید",
                    Text = $"مقاله جدید «{title.Text}» ثبت شد.",
                    Read = false,
                    RecipientEmail = users.FirstOrDefault(
                        u => u.Role == "ادمین")?.Email ?? ""
                });
            }
            else
            {
                article.Title = title.Text.Trim();
                article.Authors = authors.Text.Trim();
                article.Year = yr;
                article.Category = cat.SelectedItem.ToString()!;
                article.Visibility = vis.SelectedItem?.ToString() ?? "خصوصی";
                article.Doi = doi.Text.Trim();
                article.File = storedFile;

                if (article.OwnerId != currentUserId)
                {
                    notifications.Add(new NotificationItem
                    {
                        Title = "ویرایش مقاله اشتراکی",
                        Text = $"مقاله «{article.Title}» توسط گیرنده دارای سطح Edit ویرایش شد.",
                        Read = false
                    });
                }
            }

            form.Close();

            MessageBox.Show("اطلاعات مقاله در داده‌های نمونه ذخیره شد.");

            Navigate(article == null ? "مقالات من" : "جزئیات مقاله");
        }, true);

        saveButton.Width = 180;
        saveButton.Height = 42;
        saveButton.Margin = new Padding(0, 12, 0, 15);

        panel.Controls.Add(saveButton);

        form.Controls.Add(panel);
        form.ShowDialog();
    }


    private void ShowReadingList()
    {
        ResetContent("فهرست مطالعه"); if (_body == null) return;
        AddText(_body, "وضعیت مطالعه برای هر کاربر مستقل نگهداری می‌شود.", 10, 20, 900, 30);
        var y = 55;
        foreach (var item in reading.Where(x => x.UserId == currentUserId).ToList())
        {
            AddText(_body, item.Title, y, 20, 420, 32, 11, true);
            var combo = new ComboBox { Left = 470, Top = y, Width = 150 }; combo.Items.AddRange(new object[] { "ToRead", "Reading", "Completed" }); combo.SelectedItem = item.State;
            combo.SelectedIndexChanged += (_, __) => item.State = combo.SelectedItem?.ToString() ?? item.State;
            _body.Controls.Add(combo);
            var del = MakeButton("حذف از فهرست", () => { reading.Remove(item); ShowReadingList(); }, false); del.SetBounds(650, y - 3, 130, 34); _body.Controls.Add(del);
            y += 52;
        }
    }


    private void ShowNotes()
    {
        ResetContent("خلاصه‌ها و یادداشت‌ها");
        if (_body == null) return;

        bool isOwner = false;

        var a = articles.FirstOrDefault(x =>
            x.Id == selectedArticleId &&
            (
                x.OwnerId == currentUserId ||
                (
                    x.Status == "Active" &&
                    shares.Any(sh =>
                        sh.ArticleId == x.Id &&
                        string.Equals(sh.To, currentUserEmail, StringComparison.OrdinalIgnoreCase) &&
                        sh.Status == "Active")
                )
            ));

        if (a == null)
        {
            a = articles.FirstOrDefault(x =>
                x.OwnerId == currentUserId &&
                x.Status != "Archived");
        }

        if (a == null)
        {
            AddText(_body,
                "برای ثبت خلاصه یا یادداشت، ابتدا یک مقاله متعلق به خود یا مقاله اشتراکی را باز کنید.",
                20);
            return;
        }

        isOwner = a.OwnerId == currentUserId;

        var incomingShare = shares.FirstOrDefault(sh =>
            sh.ArticleId == a.Id &&
            string.Equals(sh.To, currentUserEmail, StringComparison.OrdinalIgnoreCase) &&
            sh.Status == "Active");

        bool canEditShared = incomingShare != null &&
                             incomingShare.Level == "Edit";

        AddText(_body, a.Title, 10, 20, 930, 32, 15, true);
        AddText(_body,
            "خلاصه‌های مقاله و یادداشت‌های شخصی شما در بخش‌های جداگانه مدیریت می‌شوند.",
            48, 20, 930, 30);

        int y = 90;

        // خلاصه‌های انتخاب‌شده توسط مالک برای گیرنده اشتراک
        if (!isOwner && incomingShare != null)
        {
            AddText(_body, "خلاصه‌های به‌اشتراک‌گذاشته‌شده",
                y, 20, 900, 28, 13, true);
            y += 38;

            var sharedTitles = (incomingShare.SharedSummaryTitles ?? "")
                .Split('|', StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .ToList();

            var sharedSummaries = summaries
                .Where(sm =>
                    sm.ArticleId == a.Id &&
                    sm.OwnerId == a.OwnerId &&
                    sharedTitles.Any(title =>
                        string.Equals(title, sm.Title,
                            StringComparison.OrdinalIgnoreCase)))
                .ToList();

            if (sharedSummaries.Count == 0)
            {
                AddText(_body,
                    "خلاصه‌ای برای شما به اشتراک گذاشته نشده است.",
                    y, 25, 900, 28);
                y += 40;
            }
            else
            {
                foreach (var sm in sharedSummaries)
                {
                    AddText(_body, sm.Title, y, 25, 900, 25, 11, true);
                    y += 30;

                    if (canEditShared)
                    {
                        var sharedBox = new TextBox
                        {
                            Multiline = true,
                            Width = 780,
                            Height = 85,
                            Text = sm.Text,
                            Left = 20,
                            Top = y
                        };

                        _body.Controls.Add(sharedBox);
                        y += 95;

                        var saveShared = MakeButton(
                            "ذخیره تغییر خلاصه مشترک",
                            () =>
                            {
                                if (string.IsNullOrWhiteSpace(sharedBox.Text))
                                {
                                    MessageBox.Show("متن خلاصه نمی‌تواند خالی باشد.");
                                    return;
                                }

                                sm.Text = sharedBox.Text;

                                notifications.Add(new NotificationItem
                                {
                                    Title = "ویرایش خلاصه اشتراکی",
                                    Text = $"خلاصه مقاله «{a.Title}» توسط گیرنده دارای سطح Edit تغییر کرد.",
                                    Read = false,
                                    RecipientEmail = users.FirstOrDefault(
                                        u => u.Id == a.OwnerId)?.Email ?? ""
                                });

                                MessageBox.Show("خلاصه مشترک به‌روزرسانی شد.");
                            },
                            false);

                        saveShared.SetBounds(20, y, 190, 36);
                        _body.Controls.Add(saveShared);
                        y += 48;
                    }
                    else
                    {
                        AddText(_body, sm.Text, y, 25, 900, 75, 10);
                        y += 85;
                    }
                }
            }

            y += 15;
        }

        // خلاصه شخصی کاربر فعلی
        AddText(_body, "خلاصه شخصی شما",
            y, 20, 900, 28, 13, true);
        y += 38;

        var mySummary = summaries.FirstOrDefault(x =>
            x.ArticleId == a.Id &&
            x.OwnerId == currentUserId);

        var summaryBox = new TextBox
        {
            Multiline = true,
            Width = 780,
            Height = 100,
            Text = mySummary?.Text ?? "",
            Left = 20,
            Top = y
        };

        _body.Controls.Add(summaryBox);
        y += 110;

        var shared = new CheckBox
        {
            Text = "این خلاصه برای گیرندگان اشتراک قابل انتخاب باشد",
            Checked = mySummary?.Shared ?? false,
            Left = 20,
            Top = y,
            Width = 430,
            Visible = isOwner
        };

        _body.Controls.Add(shared);

        if (isOwner)
            y += 35;

        var save = MakeButton("ذخیره خلاصه شخصی", () =>
        {
            if (string.IsNullOrWhiteSpace(summaryBox.Text))
            {
                MessageBox.Show("لطفاً متن خلاصه را وارد کنید.");
                return;
            }

            var s = summaries.FirstOrDefault(x =>
                x.ArticleId == a.Id &&
                x.OwnerId == currentUserId);

            if (s == null)
            {
                s = new SummaryItem
                {
                    ArticleId = a.Id,
                    Title = a.Title,
                    OwnerId = currentUserId
                };

                summaries.Add(s);
            }

            s.Text = summaryBox.Text.Trim();

            if (isOwner)
                s.Shared = shared.Checked;

            MessageBox.Show("خلاصه شخصی شما ذخیره شد.");
        });

        save.SetBounds(20, y, 160, 38);
        _body.Controls.Add(save);

        y += 65;

        // یادداشت خصوصی کاربر فعلی
        AddText(_body, "یادداشت شخصی (فقط برای شما)",
            y, 20, 900, 28, 13, true);
        y += 38;

        var myNote = notes.FirstOrDefault(x =>
            x.ArticleId == a.Id &&
            x.OwnerId == currentUserId);

        var noteBox = new TextBox
        {
            Multiline = true,
            Width = 780,
            Height = 100,
            Text = myNote?.Text ?? "",
            Left = 20,
            Top = y
        };

        _body.Controls.Add(noteBox);
        y += 110;

        var saveNote = MakeButton("ذخیره یادداشت خصوصی", () =>
        {
            var n = notes.FirstOrDefault(x =>
                x.ArticleId == a.Id &&
                x.OwnerId == currentUserId);

            if (n == null)
            {
                n = new NoteItem
                {
                    ArticleId = a.Id,
                    OwnerId = currentUserId
                };

                notes.Add(n);
            }

            n.Text = noteBox.Text;

            MessageBox.Show(
                "یادداشت خصوصی ذخیره شد و با گیرندگان اشتراک‌گذاری نمی‌شود.");
        });

        saveNote.SetBounds(20, y, 180, 38);
        _body.Controls.Add(saveNote);
    }


    private void ShowShares()
    {
        ResetContent("مقالات اشتراکی"); 
        if (_body == null) return;
        AddText(_body, "اشتراک‌های فعال دریافتی و ارسالی؛ لغو اشتراک فقط توسط مالک انجام می‌شود.", 10, 20, 950, 32);
        var mine = shares.Where(x => x.Status == "Active" && (x.To == currentUserEmail || x.From == currentUserName)).Select(x => new { شناسه = x.Id, ArticleId = x.ArticleId, مقاله = articles.FirstOrDefault(a => a.Id == x.ArticleId)?.Title, فرستنده = x.From, گیرنده = x.To, سطح = x.Level, وضعیت = x.Status }).ToList();
        var g = new DataGridView { Left = 20, Top = 55, Width = 950, Height = 300, DataSource = mine, AutoGenerateColumns = true, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, BackColor = Color.FromArgb(33, 26, 43) }; 
        g.DefaultCellStyle.BackColor = Color.FromArgb(33, 26, 43); 
        g.DefaultCellStyle.ForeColor = Color.FromArgb(233, 221, 240); 
        g.CellDoubleClick += (_, __) => { 
            if (g.CurrentRow?.Cells["ArticleId"].Value is int articleId) { selectedArticleId = articleId; Navigate("جزئیات مقاله"); } }; 
        _body.Controls.Add(g);
        var revokeOptions = new ComboBox { Left = 20, Top = 375, Width = 450, DropDownStyle = ComboBoxStyle.DropDownList };
        var ownedActive = shares.Where(x => x.Status == "Active" && x.From == currentUserName).ToList();
        foreach (var sh in ownedActive) revokeOptions.Items.Add($"#{sh.Id} | {articles.FirstOrDefault(a => a.Id == sh.ArticleId)?.Title} | {sh.To}");
        if (revokeOptions.Items.Count > 0) revokeOptions.SelectedIndex = 0; 
        _body.Controls.Add(revokeOptions);
        var revoke = MakeButton("لغو اشتراک انتخاب‌شده", () => { 
            if (revokeOptions.SelectedIndex < 0) { 
                MessageBox.Show("اشتراک ارسالی فعالی برای لغو وجود ندارد."); 
                return; } var sh = ownedActive[revokeOptions.SelectedIndex]; 
            sh.Status = "Revoked"; 
            notifications.Add(new NotificationItem { Title = "لغو اشتراک", Text = $"دسترسی شما به مقاله «{articles.FirstOrDefault(a => a.Id == sh.ArticleId)?.Title}» لغو شد.", Read = false, RecipientEmail = sh.To }); 
            MessageBox.Show("اشتراک لغو شد؛ سوابق شخصی گیرنده حفظ می‌شود."); 
            ShowShares(); }, false); 
        revoke.SetBounds(490, 373, 190, 38); 
        _body.Controls.Add(revoke);
        AddText(_body, "اشتراک‌گذاری جدید فقط از جزئیات مقاله و توسط مالک آغاز می‌شود. گیرنده امکان بازاشتراک‌گذاری ندارد.", 430, 20, 950, 45, 10);
    }

    private void ShowShareForm(Article article)
    {
        if (currentUserId <= 0 ||
            article.OwnerId != currentUserId ||
            article.Status != "Active")
        {
            MessageBox.Show("فقط مالک مقاله فعال می‌تواند آن را به اشتراک بگذارد.");
            return;
        }

        // رنگ‌بندی هماهنگ با سایر فرم‌ها
        Color formBack = Color.FromArgb(35, 38, 48);
        Color inputBack = Color.FromArgb(55, 59, 72);
        Color textColor = Color.FromArgb(240, 240, 245);
        Color mutedColor = Color.FromArgb(190, 195, 205);

        // انتخاب گیرنده
        var recipient = new ComboBox
        {
            Width = 370,
            Height = 34,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = inputBack,
            ForeColor = textColor,
            Font = new Font("Tahoma", 10)
        };

        foreach (var u in users.Where(
            u => u.Id != currentUserId && u.Role == "پژوهشگر"))
        {
            recipient.Items.Add(u.Email);
        }

        if (recipient.Items.Count > 0)
            recipient.SelectedIndex = 0;

        // انتخاب سطح دسترسی
        var level = new ComboBox
        {
            Width = 200,
            Height = 34,
            DropDownStyle = ComboBoxStyle.DropDownList,
            BackColor = inputBack,
            ForeColor = textColor,
            Font = new Font("Tahoma", 10)
        };

        level.Items.AddRange(new object[] { "Read", "Edit" });
        level.SelectedIndex = 0;

        // انتخاب خلاصه‌های قابل اشتراک
        var summaryIds = new CheckedListBox
        {
            Width = 370,
            Height = 115,
            BackColor = inputBack,
            ForeColor = textColor,
            Font = new Font("Tahoma", 9),
            BorderStyle = BorderStyle.Solid
        };

        foreach (var sm in summaries.Where(
            x => x.ArticleId == article.Id &&
                 x.OwnerId == currentUserId))
        {
            summaryIds.Items.Add(sm.Title, true);
        }

        // فرم اصلی
        var f = new Form
        {
            Text = "اشتراک‌گذاری مقاله",
            Width = 500,
            Height = 540,
            MinimumSize = new Size(430, 440),
            StartPosition = FormStartPosition.CenterScreen,
            RightToLeft = RightToLeft.Yes,
            BackColor = formBack,
            ForeColor = textColor,

            // سربرگ بنفش
            HeaderBackColor = Color.FromArgb(91, 63, 125),
            HeaderForeColor = Color.White
        };

        // پنل دارای اسکرول
        var p = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(22),
            AutoScroll = true,
            BackColor = formBack,
            ForeColor = textColor
        };

        // نمایش عنوان مقاله
        var articleLabel = MakeLabel(
            "مقاله انتخاب‌شده: " + article.Title, 10);

        articleLabel.ForeColor = mutedColor;
        articleLabel.Width = 420;
        articleLabel.Height = 45;
        articleLabel.AutoSize = false;

        p.Controls.Add(articleLabel);

        // افزودن فیلدها
        void AddField(string title, Control control)
        {
            var label = MakeLabel(title, 10);
            label.ForeColor = textColor;
            label.Width = 420;
            label.Height = 27;

            control.Margin = new Padding(0, 3, 0, 15);

            p.Controls.Add(label);
            p.Controls.Add(control);
        }

        AddField("گیرنده (پژوهشگر ثبت‌نام‌شده)", recipient);
        AddField("سطح دسترسی", level);
        AddField("خلاصه‌های مجاز برای اشتراک", summaryIds);

        // راهنمای انتخاب خلاصه‌ها
        var hint = MakeLabel(
            "خلاصه‌های انتخاب‌شده برای گیرنده قابل مشاهده خواهند بود.", 9);

        hint.ForeColor = mutedColor;
        hint.Width = 420;
        hint.Height = 35;

        p.Controls.Add(hint);

        // دکمه ثبت اشتراک
        var saveButton = MakeButton("ثبت اشتراک", () =>
        {
            if (recipient.SelectedItem == null)
            {
                MessageBox.Show("گیرنده معتبر انتخاب کنید.");
                return;
            }

            string email = recipient.SelectedItem.ToString()!;

            if (shares.Any(x =>
                x.ArticleId == article.Id &&
                x.To == email &&
                x.Status == "Active"))
            {
                MessageBox.Show(
                    "برای این مقاله و گیرنده، اشتراک فعال وجود دارد.");
                return;
            }

            var shareSummaries = summaries
                .Where(x =>
                    x.ArticleId == article.Id &&
                    x.OwnerId == currentUserId)
                .ToList();

            var chosenTitles = shareSummaries
                .Where((sm, index) =>
                    index < summaryIds.Items.Count &&
                    summaryIds.GetItemChecked(index))
                .Select(sm => sm.Title);

            shares.Add(new Share
            {
                Id = shares.Count == 0
                    ? 1
                    : shares.Max(x => x.Id) + 1,

                ArticleId = article.Id,
                From = currentUserName,
                To = email,
                Level = level.SelectedItem?.ToString() ?? "Read",
                Status = "Active",
                SharedSummaryTitles = string.Join("|", chosenTitles)
            });

            notifications.Add(new NotificationItem
            {
                Title = "اشتراک مقاله",
                Text = $"مقاله «{article.Title}» با شما به اشتراک گذاشته شد.",
                Read = false,
                RecipientEmail = email
            });

            f.Close();

            MessageBox.Show(
                "اشتراک ثبت شد و اعلان نمونه برای گیرنده ایجاد شد.");
        }, true);

        saveButton.Width = 170;
        saveButton.Height = 42;
        saveButton.Margin = new Padding(0, 15, 0, 15);

        p.Controls.Add(saveButton);

        f.Controls.Add(p);
        f.ShowDialog();
    }

    private void ArchiveArticle(Article article)
    {
        if (article.OwnerId != currentUserId) { MessageBox.Show("فقط مالک مقاله می‌تواند آن را بایگانی کند."); return; }
        if (MessageBox.Show("مقاله بایگانی شود؟ اشتراک‌های فعال آن لغو می‌شوند و سوابق شخصی گیرندگان حذف نمی‌شود.", "تأیید بایگانی", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        article.Status = "Archived"; 
        foreach (var sh in shares.Where(x => x.ArticleId == article.Id && x.Status == "Active")) { sh.Status = "Revoked"; notifications.Add(new NotificationItem { Title = "بایگانی مقاله", Text = $"مقاله «{article.Title}» بایگانی شد و دسترسی اشتراکی پایان یافت.", Read = false, RecipientEmail = sh.To }); }
        notifications.Add(new NotificationItem { Title = "بایگانی مقاله", Text = $"مقاله «{article.Title}» بایگانی شد.", Read = false, RecipientEmail = currentUserEmail }); 
        Navigate("مقالات من");
    }


    private void ShowCommentForm(Article a)
    {
        if (currentRole == "مهمان")
        {
            Navigate("ورود و ثبت‌نام");
            return;
        }

        // رنگ‌بندی هماهنگ با فرم ثبت مقاله
        Color formBack = Color.FromArgb(35, 38, 48);
        Color inputBack = Color.FromArgb(55, 59, 72);
        Color textColor = Color.FromArgb(240, 240, 245);

        // کادر نوشتن نظر
        var t = new TextBox
        {
            Multiline = true,
            Width = 390,
            Height = 130,
            BackColor = inputBack,
            ForeColor = textColor,
            Font = new Font("Tahoma", 10),
            BorderStyle = BorderStyle.Solid
        };

        // فرم اصلی
        var f = new Form
        {
            Text = "ثبت نظر عمومی",
            Width = 480,
            Height = 330,
            MinimumSize = new Size(420, 280),
            StartPosition = FormStartPosition.CenterScreen,
            RightToLeft = RightToLeft.Yes,
            BackColor = formBack,
            ForeColor = textColor,

            // سربرگ بنفش
            HeaderBackColor = Color.FromArgb(91, 63, 125),
            HeaderForeColor = Color.White
        };

        // پنل دارای اسکرول
        var p = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(22),
            AutoScroll = true,
            BackColor = formBack,
            ForeColor = textColor
        };

        // عنوان فیلد
        var label = MakeLabel("متن نظر خود را وارد کنید", 10);
        label.ForeColor = textColor;
        label.Width = 400;
        label.Height = 28;

        t.Margin = new Padding(0, 5, 0, 15);

        p.Controls.Add(label);
        p.Controls.Add(t);

        // دکمه ثبت نظر
        var saveButton = MakeButton("ثبت نظر", () =>
        {
            if (string.IsNullOrWhiteSpace(t.Text))
            {
                MessageBox.Show("متن نظر را وارد کنید.");
                return;
            }

            comments.Add(new CommentItem
            {
                ArticleId = a.Id,
                Author = currentUserName,
                Text = t.Text,
                Date = DateTime.Now.ToString("yyyy/MM/dd")
            });

            f.Close();
            ShowArticleDetails();
        }, true);

        saveButton.Width = 150;
        saveButton.Height = 42;
        saveButton.Margin = new Padding(0, 10, 0, 15);

        p.Controls.Add(saveButton);

        f.Controls.Add(p);
        f.ShowDialog();
    }


    private void ShowFeedbackForm(Article a)
    {
        if (currentRole == "مهمان")
        {
            Navigate("ورود و ثبت‌نام");
            return;
        }

        // رنگ‌بندی هماهنگ با سایر فرم‌ها
        Color formBack = Color.FromArgb(35, 38, 48);
        Color inputBack = Color.FromArgb(55, 59, 72);
        Color textColor = Color.FromArgb(240, 240, 245);

        // انتخاب بخش مقاله
        var section = new ComboBox
        {
            Width = 220,
            Height = 32
        };

        section.Items.AddRange(new object[]
        {
        "Introduction",
        "Methodology",
        "Results",
        "Conclusion"
        });

        section.SelectedIndex = 0;

        // انتخاب امتیاز
        var score = new ComboBox
        {
            Width = 150,
            Height = 32
        };

        score.Items.AddRange(new object[]
        {
        "1", "2", "3", "4", "5"
        });

        score.SelectedItem = "5";

        // متن بازخورد
        var t = new TextBox
        {
            Width = 390,
            Height = 110,
            Multiline = true,
            BackColor = inputBack,
            ForeColor = textColor,
            Font = new Font("Tahoma", 10)
        };

        // تنظیم رنگ ورودی‌ها
        foreach (var input in new Control[] { section, score })
        {
            input.BackColor = inputBack;
            input.ForeColor = textColor;
            input.Font = new Font("Tahoma", 10);
        }

        // فرم اصلی
        var f = new Form
        {
            Text = "ثبت بازخورد",
            Width = 480,
            Height = 450,
            MinimumSize = new Size(420, 380),
            StartPosition = FormStartPosition.CenterScreen,
            RightToLeft = RightToLeft.Yes,
            BackColor = formBack,
            ForeColor = textColor,

            // سربرگ بنفش
            HeaderBackColor = Color.FromArgb(91, 63, 125),
            HeaderForeColor = Color.White
        };

        // پنل دارای اسکرول
        var p = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(22),
            AutoScroll = true,
            BackColor = formBack,
            ForeColor = textColor
        };

        // افزودن فیلد به فرم
        void AddField(string title, Control control)
        {
            var label = MakeLabel(title, 10);
            label.ForeColor = textColor;
            label.Width = 400;
            label.Height = 27;

            control.Margin = new Padding(0, 3, 0, 14);

            p.Controls.Add(label);
            p.Controls.Add(control);
        }

        AddField("بخش مقاله", section);
        AddField("امتیاز (۱ تا ۵)", score);
        AddField("متن بازخورد", t);

        // دکمه ثبت بازخورد
        var saveButton = MakeButton("ثبت بازخورد", () =>
        {
            var sec = section.SelectedItem?.ToString() ?? "Introduction";

            if (feedback.Any(x =>
                x.ArticleId == a.Id &&
                x.Section == sec &&
                x.UserId == currentUserId))
            {
                MessageBox.Show("برای این بخش قبلاً بازخورد ثبت شده است.");
                return;
            }

            feedback.Add(new FeedbackItem
            {
                ArticleId = a.Id,
                UserId = currentUserId,
                Section = sec,
                Score = int.Parse(score.SelectedItem?.ToString() ?? "5"),
                Text = t.Text
            });

            f.Close();
            ShowArticleDetails();
        }, true);

        saveButton.Width = 160;
        saveButton.Height = 42;
        saveButton.Margin = new Padding(0, 10, 0, 15);

        p.Controls.Add(saveButton);

        f.Controls.Add(p);
        f.ShowDialog();
    }


    private void ShowMyComments()
    {
        ResetContent("نظرات من"); 
        if (_body == null) return;
        AddText(_body, "سوابق نظر و بازخورد شما حتی در صورت لغو اشتراک یا تعلیق مقاله حفظ می‌شود.", 10, 20, 950, 32);
        AddText(_body, "نظرهای عمومی ثبت‌شده توسط شما", 55, 20, 900, 28, 12, true); 
        int y = 90;
        foreach (var c in comments.Where(x => x.Author == currentUserName)) { AddText(_body, $"{articles.FirstOrDefault(a => a.Id == c.ArticleId)?.Title ?? "مقاله بایگانی/تعلیق‌شده"} | {c.Date} | {c.Text}", y, 25, 920, 45, 10); y += 50; }
        y += 10; 
        AddText(_body, "بازخوردهای ساختاریافته ثبت‌شده توسط شما", y, 20, 900, 28, 12, true); 
        y += 35;
        foreach (var f in feedback.Where(x => x.UserId == currentUserId)) { AddText(_body, $"{articles.FirstOrDefault(a => a.Id == f.ArticleId)?.Title ?? "مقاله بایگانی/تعلیق‌شده"} | {f.Section} | {f.Score}/5 | {f.Text}", y, 25, 920, 45, 10); y += 50; }
    }

    private void ShowNotifications()
    {
        ResetContent("اعلان‌ها");

        if (_body == null)
            return;

        var myNotifications = notifications
            .Where(n =>
                !string.IsNullOrWhiteSpace(n.RecipientEmail) &&
                n.RecipientEmail.Equals(
                    currentUserEmail,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();

        int y = 15;

        if (myNotifications.Count == 0)
        {
            AddText(
                _body,
                "اعلانی برای نمایش وجود ندارد.",
                y,
                20,
                900,
                40,
                11
            );

            return;
        }

        foreach (var n in myNotifications)
        {
            AddText(
                _body,
                (n.Read ? "✓ " : "● ") + n.Title + " — " + n.Text,
                y,
                20,
                900,
                40,
                11,
                !n.Read
            );

            y += 48;
        }

        var b = MakeButton(
            "علامت‌گذاری همه به‌عنوان خوانده‌شده",
            () =>
            {
                foreach (var n in myNotifications)
                    n.Read = true;

                ShowNotifications();
            }
        );

        b.SetBounds(20, y + 10, 240, 38);
        _body.Controls.Add(b);
    }

    private void ShowProfile()
    {
        ResetContent("پروفایل");
        if (_body == null) return;

        var me = users.FirstOrDefault(x => x.Id == currentUserId);
        if (me == null) return;

        Color cardColor = Color.FromArgb(33, 26, 43);
        Color mutedColor = Color.FromArgb(205, 190, 215);

        AddText(_body, "مدیریت اطلاعات حساب کاربری", 15, 20, 900, 35, 15, true);

        // کارت اطلاعات حساب
        var infoCard = new Panel
        {
            Left = 20,
            Top = 65,
            Width = 650,
            Height = 145,
            BackColor = cardColor,
            BorderStyle = BorderStyle.Solid
        };

        var nameLabel = MakeLabel("نام و نام خانوادگی", 10, mutedColor, true);
        nameLabel.SetBounds(20, 15, 250, 25);
        infoCard.Controls.Add(nameLabel);

        var name = new TextBox
        {
            Text = me.Name,
            Left = 20,
            Top = 43,
            Width = 580,
            Height = 32
        };
        infoCard.Controls.Add(name);

        var emailLabel = MakeLabel("آدرس ایمیل", 10, mutedColor, true);
        emailLabel.SetBounds(20, 82, 250, 25);
        infoCard.Controls.Add(emailLabel);

        var email = new TextBox
        {
            Text = me.Email,
            Left = 20,
            Top = 108,
            Width = 580,
            Height = 30
        };
        infoCard.Controls.Add(email);

        _body.Controls.Add(infoCard);

        // کارت تصویر پروفایل
        var imageCard = new Panel
        {
            Left = 20,
            Top = 225,
            Width = 650,
            Height = 190,
            BackColor = cardColor,
            BorderStyle = BorderStyle.Solid
        };

        AddText(imageCard, "تصویر پروفایل", 12, 20, 550, 28, 12, true);

        var avatar = new PictureBox
        {
            Left = 20,
            Top = 48,
            Width = 88,
            Height = 88,
            SizeMode = PictureBoxSizeMode.Zoom,
            BorderStyle = BorderStyle.None
        };

        avatar.Image = CreateCircularAvatar(me.ImagePath);
        imageCard.Controls.Add(avatar);

        var imageInfo = MakeLabel(
            string.IsNullOrWhiteSpace(me.ImagePath)
                ? "تصویر پیش‌فرض"
                : "تصویر انتخاب‌شده: " + me.ImagePath,
            9,
            mutedColor);

        imageInfo.SetBounds(125, 52, 480, 28);
        imageCard.Controls.Add(imageInfo);

        var imageUpload = new Upload
        {
            Text = "انتخاب تصویر جدید",
            AllowedFileTypes = ".png,.jpg,.jpeg",
            MaxFileSize = 2 * 1024 * 1024,
            Width = 210,
            Height = 38
        };

        imageUpload.Uploading += (_, e) =>
        {
            if (e.FileSizes.Any(size => size > 2 * 1024 * 1024))
            {
                e.Cancel = true;
                MessageBox.Show("حجم تصویر باید حداکثر ۲ مگابایت باشد.");
            }
        };

        imageUpload.Uploaded += (_, e) =>
        {
            if (e.Files.Count == 0) return;

            var posted = e.Files[0];
            var ext = Path.GetExtension(posted.FileName).ToLowerInvariant();

            if (ext != ".png" && ext != ".jpg" && ext != ".jpeg")
            {
                MessageBox.Show("فقط PNG و JPG مجاز است.");
                return;
            }

            var dir = Application.MapPath("uploads/profiles");
            Directory.CreateDirectory(dir);

            var file = Guid.NewGuid().ToString("N") + ext;
            var fullPath = Path.Combine(dir, file);

            posted.SaveAs(fullPath);

            me.ImagePath = "uploads/profiles/" + file;
            imageInfo.Text = "تصویر انتخاب‌شده: " + me.ImagePath;
            avatar.Image = CreateCircularAvatar(me.ImagePath);

            RefreshHeaderAvatar();
        };

        imageUpload.SetBounds(125, 88, 210, 38);
        imageCard.Controls.Add(imageUpload);

        var removeImage = MakeButton("حذف تصویر", () =>
        {
            me.ImagePath = "";
            imageInfo.Text = "تصویر پیش‌فرض";
            avatar.Image = CreateCircularAvatar("");
            RefreshHeaderAvatar();
        }, false);

        removeImage.SetBounds(350, 88, 120, 38);
        imageCard.Controls.Add(removeImage);

        _body.Controls.Add(imageCard);

        // دکمه ذخیره
        var saveButton = MakeButton("ذخیره تغییرات", () =>
        {
            if (string.IsNullOrWhiteSpace(name.Text) ||
                !email.Text.Contains("@"))
            {
                MessageBox.Show("نام و ایمیل معتبر وارد کنید.");
                return;
            }

            if (users.Any(x =>
                x.Id != me.Id &&
                x.Email.Equals(email.Text, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("این ایمیل قبلاً ثبت شده است.");
                return;
            }

            me.Name = name.Text.Trim();
            me.Email = email.Text.Trim();

            currentUserName = me.Name;
            currentUserEmail = me.Email;
            userLabel.Text = currentUserName;

            RefreshHeaderAvatar();

            MessageBox.Show("پروفایل در داده‌های نمونه به‌روزرسانی شد.");
        });

        saveButton.SetBounds(20, 435, 160, 42);
        _body.Controls.Add(saveButton);
    }

    private void ShowAdmin()
    {
        ResetContent("مدیریت سامانه"); 
        if (_body == null) return;
        AddText(_body, "ابزارهای مدیریتی — فقط در نقش ادمین", 10, 20, 900, 32, 13, true);
        var actions = new FlowLayoutPanel { Left = 20, Top = 60, Width = 900, Height = 60 };
        actions.Controls.Add(MakeButton("گزارش‌ها", () => Navigate("گزارش‌های مدیریتی")));
        actions.Controls.Add(MakeButton("کاربران و دسته‌ها", () => Navigate("مدیریت کاربران و دسته‌ها"), false));
        actions.Controls.Add(MakeButton("تعلیق / رفع تعلیق مقاله", () => SuspendArticle(), false));
        _body.Controls.Add(actions);
        var adminGrid = new DataGridView { Left = 20, Top = 145, Width = 950, Height = 260, AutoGenerateColumns = true, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, DataSource = articles };
        adminGrid.SelectionChanged += (_, __) => { 
            if (adminGrid.CurrentRow?.DataBoundItem is Article selected) selectedArticleId = selected.Id; }; 
        _body.Controls.Add(adminGrid);
        AddText(_body, "مدیریت نظرهای عمومی", 425, 20, 900, 28, 12, true);
        var commentGrid = new DataGridView { Left = 20, Top = 460, Width = 950, Height = 150, AutoGenerateColumns = true, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, DataSource = comments.Select(c => new { مقاله = articles.FirstOrDefault(a => a.Id == c.ArticleId)?.Title, نویسنده = c.Author, متن = c.Text, تاریخ = c.Date }).ToList() }; 
        _body.Controls.Add(commentGrid);
        var removeComment = MakeButton("حذف آخرین نظر نامناسب", () => { if (comments.Count == 0) { MessageBox.Show("نظری برای حذف وجود ندارد."); return; } 
            comments.RemoveAt(comments.Count - 1); 
            ShowAdmin(); }, false); 
        removeComment.SetBounds(20, 620, 190, 38); 
        _body.Controls.Add(removeComment);
    }
    private void SuspendArticle()
    {
        var a = articles.FirstOrDefault(x => x.Id == selectedArticleId); 
        if (a == null) return;
        if (a.Status == "Archived") 
        { MessageBox.Show("مقاله بایگانی‌شده قابل رفع تعلیق نیست."); 
            return; }
        if (a.Status == "Suspended") { a.Status = "Active"; MessageBox.Show("تعلیق برداشته شد؛ اشتراک‌های قبلی خودکار فعال نمی‌شوند."); }
        else { a.Status = "Suspended"; var ownerEmail = users.FirstOrDefault(u => u.Id == a.OwnerId)?.Email ?? ""; notifications.Add(new NotificationItem { Title = "تعلیق مقاله", Text = $"مقاله {a.Title} توسط ادمین تعلیق شد.", Read = false, RecipientEmail = ownerEmail }); 
            foreach (var sh in shares.Where(x => x.ArticleId == a.Id && x.Status == "Active")) { sh.Status = "Invalidated"; notifications.Add(new NotificationItem { Title = "تعلیق مقاله", Text = $"مقاله {a.Title} تعلیق شد؛ دسترسی شما قطع شد.", Read = false, RecipientEmail = sh.To }); } }
        MessageBox.Show("وضعیت مقاله به‌روزرسانی شد.");
        ShowAdmin();
    }

    private void ShowReports()
    {
        ResetContent("گزارش‌های مدیریتی");
        if (_body == null) return;

        int y = 20;

        AddText(_body, "نمای کلی عملکرد سامانه", y, 20, 900, 32, 16, true);
        y += 48;

        // کارت‌های آماری
        var active = articles.Where(a => a.Status == "Active").ToList();

        int pub = active.Count(a => a.Visibility == "عمومی");
        int priv = active.Count(a => a.Visibility == "خصوصی");

        AddCard(_body, "کل کاربران ثبت‌نام‌شده", users.Count.ToString(), 20, y);
        AddCard(_body, "کل مقالات ثبت‌شده", articles.Count.ToString(), 240, y);
        AddCard(_body, "مقالات عمومی فعال", pub.ToString(), 460, y);
        AddCard(_body, "مقالات خصوصی فعال", priv.ToString(), 680, y);

        y += 130;

        // RPT-01
        AddText(_body, "RPT-01 | تعداد مقالات بر اساس دسته‌بندی", y, 20, 900, 30, 13, true);
        y += 38;

        int categoryX = 20;

        foreach (var c in categories)
        {
            int count = active.Count(a => a.Category == c);

            var card = new Panel
            {
                Left = categoryX,
                Top = y,
                Width = 205,
                Height = 65,
                BackColor = Color.FromArgb(33, 26, 43),
                BorderStyle = BorderStyle.Solid
            };

            var label = MakeLabel(c, 10, ink, true);
            label.SetBounds(10, 7, 180, 22);

            var value = MakeLabel($"{count} مقاله فعال", 12, teal, true);
            value.SetBounds(10, 32, 180, 25);

            card.Controls.Add(label);
            card.Controls.Add(value);
            _body.Controls.Add(card);

            categoryX += 220;

            if (categoryX > 680)
            {
                categoryX = 20;
                y += 78;
            }
        }

        y += categoryX == 20 ? 85 : 78;

        // RPT-02
        AddText(_body, "RPT-02 | مقالات محبوب و پر اشتراک", y, 20, 900, 30, 13, true);
        y += 38;

        var popular = articles
            .Where(a => a.Status == "Active")
            .OrderByDescending(a => shares.Count(s =>
                s.ArticleId == a.Id && s.Status == "Active"))
            .ThenByDescending(a => a.CreatedAt)
            .Take(5)
            .ToList();

        if (popular.Count == 0)
        {
            AddText(_body, "مقاله فعالی برای نمایش وجود ندارد.", y, 35, 850, 28);
            y += 35;
        }

        foreach (var a in popular)
        {
            int shareCount = shares.Count(s =>
                s.ArticleId == a.Id && s.Status == "Active");

            var row = new Panel
            {
                Left = 20,
                Top = y,
                Width = 880,
                Height = 42,
                BackColor = Color.FromArgb(33, 26, 43)
            };

            var title = MakeLabel(a.Title, 10, ink, true);
            title.SetBounds(12, 8, 650, 26);

            var count = MakeLabel($"{shareCount} اشتراک فعال", 10, teal, true);
            count.SetBounds(670, 8, 195, 26);

            row.Controls.Add(title);
            row.Controls.Add(count);
            _body.Controls.Add(row);

            y += 48;
        }

        y += 15;

        // RPT-03
        AddText(_body, "RPT-03 | نسبت مقالات عمومی به خصوصی", y, 20, 900, 30, 13, true);
        y += 38;

        int total = Math.Max(1, pub + priv);

        var ratioPanel = new Panel
        {
            Left = 20,
            Top = y,
            Width = 880,
            Height = 65,
            BackColor = Color.FromArgb(33, 26, 43)
        };

        var ratioText = MakeLabel(
            $"عمومی: {pub} مورد ({pub * 100 / total}٪)     |     خصوصی: {priv} مورد ({priv * 100 / total}٪)",
            11, ink, true);

        ratioText.SetBounds(15, 17, 850, 30);
        ratioPanel.Controls.Add(ratioText);
        _body.Controls.Add(ratioPanel);

        y += 85;

        // RPT-04
        AddText(_body, "RPT-04 | نمای کلی سامانه", y, 20, 900, 30, 13, true);
        y += 38;

        var overview = new Panel
        {
            Left = 20,
            Top = y,
            Width = 880,
            Height = 60,
            BackColor = Color.FromArgb(33, 26, 43)
        };

        var overviewText = MakeLabel(
            $"کاربران ثبت‌نام‌شده: {users.Count}       |       کل مقالات ثبت‌شده: {articles.Count}",
            11, ink, true);

        overviewText.SetBounds(15, 15, 850, 30);
        overview.Controls.Add(overviewText);
        _body.Controls.Add(overview);

        y += 80;

        // RPT-05
        AddText(_body, "RPT-05 | مقالات جدید در هفت روز اخیر", y, 20, 900, 30, 13, true);
        y += 38;

        var recent = articles
            .Where(a => a.Status != "Archived" && IsRecentArticle(a.CreatedAt))
            .OrderByDescending(a => a.CreatedAt)
            .ToList();

        AddText(_body, $"تعداد مقالات جدید: {recent.Count}", y, 25, 850, 28, 11, true);
        y += 38;

        foreach (var a in recent)
        {
            string owner = users.FirstOrDefault(u => u.Id == a.OwnerId)?.Name ?? "نامشخص";

            var row = new Panel
            {
                Left = 20,
                Top = y,
                Width = 880,
                Height = 48,
                BackColor = Color.FromArgb(33, 26, 43)
            };

            var articleText = MakeLabel(
                $"{a.Title}  |  مالک: {owner}  |  دسته‌بندی: {a.Category}",
                10, ink);

            articleText.SetBounds(12, 10, 850, 28);
            row.Controls.Add(articleText);
            _body.Controls.Add(row);

            y += 54;
        }

        if (recent.Count == 0)
        {
            AddText(_body, "در هفت روز اخیر مقاله جدیدی ثبت نشده است.", y, 35, 850, 28);
        }
    }


    private void ShowUsersCategories()
    {
        ResetContent("مدیریت کاربران و دسته‌ها");
        if (_body == null) return;

        int y = 20;

        // بخش کاربران
        AddText(_body, "کاربران ثبت‌نام‌شده", y, 20, 900, 32, 14, true);
        y += 42;

        var g = new DataGridView
        {
            Left = 20,
            Top = y,
            Width = 900,
            Height = 190,
            ReadOnly = true,
            AllowUserToAddRows = false,
            RowHeadersVisible = false,
            AutoGenerateColumns = true,
            DataSource = users.Select(u => new
            {
                شناسه = u.Id,
                نام = u.Name,
                ایمیل = u.Email,
                نقش = u.Role
            }).ToList(),
            BackColor = Color.FromArgb(33, 26, 43)
        };

        g.DefaultCellStyle.BackColor = Color.FromArgb(33, 26, 43);
        g.DefaultCellStyle.ForeColor = Color.FromArgb(233, 221, 240);
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(53, 38, 64);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

        _body.Controls.Add(g);

        y += 215;

        // بخش دسته‌بندی‌ها
        AddText(_body, "دسته‌بندی‌ها", y, 20, 900, 30, 13, true);
        y += 38;

        int categoryHeight = Math.Max(65, categories.Count * 30 + 15);

        var categoryPanel = new Panel
        {
            Left = 20,
            Top = y,
            Width = 880,
            Height = categoryHeight,
            BackColor = Color.FromArgb(33, 26, 43),
            BorderStyle = BorderStyle.Solid
        };

        int categoryY = 10;

        if (categories.Count == 0)
        {
            AddText(categoryPanel, "هنوز دسته‌بندی‌ای ثبت نشده است.",
                12, 15, 800, 28);
        }
        else
        {
            foreach (var c in categories)
            {
                AddText(categoryPanel, "●  " + c,
                    categoryY, 15, 800, 27, 10, true);

                categoryY += 30;
            }
        }

        _body.Controls.Add(categoryPanel);

        y += categoryHeight + 15;

        // دکمه‌های مدیریت دسته‌بندی
        var add = MakeButton("افزودن دسته‌بندی", () =>
        {
            var name = Microsoft.VisualBasic.Interaction.InputBox(
                "نام دسته‌بندی جدید:", "دسته‌بندی");

            if (!string.IsNullOrWhiteSpace(name) &&
                !categories.Contains(name))
            {
                categories.Add(name);
                ShowUsersCategories();
            }
        }, false);

        add.SetBounds(20, y, 150, 38);
        _body.Controls.Add(add);

        var remove = MakeButton("حذف دسته‌بندی", () =>
        {
            var name = Microsoft.VisualBasic.Interaction.InputBox(
                "نام دقیق دسته‌بندی برای حذف:", "دسته‌بندی");

            if (categories.Contains(name))
            {
                if (articles.Any(a => a.Category == name))
                {
                    MessageBox.Show(
                        "این دسته‌بندی به مقاله متصل است و حذف نمی‌شود.");
                    return;
                }

                categories.Remove(name);
                ShowUsersCategories();
            }
        }, false);

        remove.SetBounds(185, y, 150, 38);
        _body.Controls.Add(remove);

        y += 55;

        // بخش تغییر نقش کاربران
        AddText(_body, "تغییر نقش کاربران", y, 20, 900, 30, 13, true);
        y += 38;

        var userPick = new ComboBox
        {
            Left = 20,
            Top = y,
            Width = 300,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        foreach (var u in users)
            userPick.Items.Add(u.Email);

        if (userPick.Items.Count > 0)
            userPick.SelectedIndex = 0;

        _body.Controls.Add(userPick);

        var rolePick = new ComboBox
        {
            Left = 335,
            Top = y,
            Width = 150,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        rolePick.Items.AddRange(new object[] { "پژوهشگر", "ادمین" });
        rolePick.SelectedIndex = 0;

        _body.Controls.Add(rolePick);

        var changeRole = MakeButton("تغییر نقش کاربر", () =>
        {
            if (userPick.SelectedIndex < 0)
                return;

            var target = users[userPick.SelectedIndex];

            if (target.Id == currentUserId &&
                rolePick.SelectedItem?.ToString() != "ادمین")
            {
                MessageBox.Show(
                    "نقش ادمین جاری را از این صفحه به پژوهشگر تغییر ندهید.");
                return;
            }

            target.Role = rolePick.SelectedItem?.ToString() ?? "پژوهشگر";

            ShowUsersCategories();
        }, false);

        changeRole.SetBounds(500, y - 2, 170, 38);
        _body.Controls.Add(changeRole);
    }

    private void ShowAuth()
    {
        ResetContent("ورود و ثبت‌نام"); 
        if (_body == null) return;
        AddText(_body, "برای استفاده از امکانات پژوهشگر، وارد حساب شوید یا حساب جدید بسازید. حساب‌های نمونه در README معرفی شده‌اند.", 15, 20, 930, 35, 13, true);
        var tabs = new TabControl
        {
            Left = 20,
            Top = 65,
            Width = 620,
            Height = 520,
            BackColor = Color.FromArgb(33, 26, 43),
            ForeColor = Color.FromArgb(240, 232, 247)
        };
        var loginTab = new TabPage("ورود کاربر")
        {
            BackColor = Color.FromArgb(33, 26, 43),
            ForeColor = Color.FromArgb(240, 232, 247)
        };
        var registerTab = new TabPage("ثبت‌نام کاربر جدید")
        {
            BackColor = Color.FromArgb(33, 26, 43),
            ForeColor = Color.FromArgb(240, 232, 247)
        };
        tabs.TabPages.Add(loginTab);
        tabs.TabPages.Add(registerTab);
        _body.Controls.Add(tabs);

        var loginEmail = new TextBox
        {
            Left = 25,
            Top = 35,
            Width = 420,
            BackColor = Color.FromArgb(48, 39, 59),
            ForeColor = Color.FromArgb(245, 239, 250)
        };
        var loginPass = new TextBox
        {
            Left = 25,
            Top = 95,
            Width = 420,
            PasswordChar = '●',
            BackColor = Color.FromArgb(48, 39, 59),
            ForeColor = Color.FromArgb(245, 239, 250)
        };
        var emailLabel = MakeLabel("ایمیل", 10, Color.FromArgb(225, 210, 238));
        emailLabel.SetBounds(25, 8, 420, 22);
        loginTab.Controls.Add(emailLabel);
        loginTab.Controls.Add(loginEmail);

        var lp = MakeLabel("رمز عبور", 10, Color.FromArgb(225, 210, 238));
        lp.SetBounds(25, 70, 400, 22);
        loginTab.Controls.Add(lp);
        loginTab.Controls.Add(loginPass);

        var showPass = new CheckBox
        {
            Text = "نمایش رمز عبور",
            Left = 25,
            Top = 135,
            Width = 180,
            BackColor = Color.FromArgb(33, 26, 43),
            ForeColor = Color.FromArgb(235, 225, 244)
        };
        showPass.CheckedChanged += (_, __) => loginPass.PasswordChar = showPass.Checked ? '\0' : '●';
        loginTab.Controls.Add(showPass);
        var login = MakeButton("ورود", () => { var u = users.FirstOrDefault(x => x.Email.Equals(loginEmail.Text.Trim(), StringComparison.OrdinalIgnoreCase) && x.Password == loginPass.Text); 
            if (u == null) { MessageBox.Show("حسابی با این ایمیل و رمز عبور پیدا نشد. در داده نمونه از ایمیل‌های تعریف‌شده استفاده کنید."); 
                return; } 
            SetSession(u); 
            MessageBox.Show("ورود با موفقیت انجام شد."); 
            Navigate("داشبورد"); }); 
        login.SetBounds(25, 180, 120, 38); 
        loginTab.Controls.Add(login);
        var inputBack = Color.FromArgb(48, 39, 59);
        var inputFore = Color.FromArgb(245, 239, 250);
        var firstName = new TextBox { Left = 25, Top = 35, Width = 190, BackColor = inputBack, ForeColor = inputFore };
        var lastName = new TextBox { Left = 245, Top = 35, Width = 190, BackColor = inputBack, ForeColor = inputFore };
        var re = new TextBox { Left = 25, Top = 105, Width = 420, BackColor = inputBack, ForeColor = inputFore };
        var rp = new TextBox { Left = 25, Top = 175, Width = 420, PasswordChar = '●', BackColor = inputBack, ForeColor = inputFore };
        var rc = new TextBox { Left = 25, Top = 245, Width = 420, PasswordChar = '●', BackColor = inputBack, ForeColor = inputFore };
        AddField(registerTab, "نام", firstName, 10, 35); var lastLabel = MakeLabel("نام خانوادگی", 10, Color.FromArgb(225, 210, 238)); 
        lastLabel.SetBounds(245, 10, 190, 22); 
        registerTab.Controls.Add(lastLabel); 
        registerTab.Controls.Add(lastName); 
        AddField(registerTab, "ایمیل", re, 80, 105); 
        AddField(registerTab, "رمز عبور", rp, 150, 175); 
        AddField(registerTab, "تکرار رمز عبور", rc, 220, 245);
        var register = MakeButton("ایجاد حساب پژوهشگر", () => { if (string.IsNullOrWhiteSpace(firstName.Text) || string.IsNullOrWhiteSpace(lastName.Text) || !re.Text.Contains("@") || rp.Text.Length < 6 || rp.Text != rc.Text) 
            { MessageBox.Show("نام، ایمیل معتبر و رمز حداقل ۶ کاراکتری یکسان را وارد کنید."); 
                return; } 
            if (users.Any(x => x.Email.Equals(re.Text.Trim(), StringComparison.OrdinalIgnoreCase))) 
            { MessageBox.Show("این ایمیل قبلاً ثبت شده است."); 
                return; } 
            var u = new UserItem { Id = users.Count == 0 ? 1 : users.Max(x => x.Id) + 1, Name = (firstName.Text.Trim() + " " + lastName.Text.Trim()), Email = re.Text.Trim(), Role = "پژوهشگر", Password = rp.Text };
            users.Add(u);

            // پیدا کردن ایمیل مدیر سامانه
            var admin = users.FirstOrDefault(x => x.Role == "ادمین");

            // ارسال اعلان ثبت‌نام فقط برای مدیر
            if (admin != null)
            {
                notifications.Add(new NotificationItem
                {
                    Title = "ثبت‌نام کاربر جدید",
                    Text = $"کاربر جدیدی با نام {u.Name} در سامانه ثبت‌نام کرد.",
                    Read = false,
                    RecipientEmail = admin.Email
                });
            }

            SetSession(u);

            MessageBox.Show("حساب پژوهشگر در داده‌های نمونه ایجاد شد.");

            Navigate("داشبورد");
        }); 
        register.SetBounds(25, 310, 190, 38); 
        registerTab.Controls.Add(register);
        AddText(_body, "نکته: این فاز از Mock Data استفاده می‌کند؛ رمزها و نشست‌ها در این نسخه صرفاً برای شبیه‌سازی رابط هستند و امنیت واقعی باید در Backend پیاده‌سازی شود.", 610, 20, 980, 55, 9);
    }
    private void AddField(Control parent, string label, TextBox box, int labelTop, int boxTop)
    {
        var l = MakeLabel(label, 10, Color.FromArgb(225, 210, 238));
        l.SetBounds(25, labelTop, 420, 22);
        parent.Controls.Add(l);
        parent.Controls.Add(box);
    }
    private void SetSession(UserItem user) { currentUserId = user.Id; currentUserName = user.Name; currentUserEmail = user.Email; currentRole = user.Role; userLabel.Text = user.Name; RefreshNavigation(); RefreshHeaderAvatar(); }
    private void RefreshHeaderAvatar() { if (headerAvatar == null) return; var me = users.FirstOrDefault(x => x.Id == currentUserId); headerAvatar.Image = CreateCircularAvatar(me?.ImagePath ?? ""); }
    private Image CreateCircularAvatar(string imagePath) { const int size = 96; var bitmap = new Bitmap(size, size); using var graphics = Graphics.FromImage(bitmap); graphics.SmoothingMode = SmoothingMode.AntiAlias; graphics.Clear(Color.Transparent); using var circle = new GraphicsPath(); circle.AddEllipse(1, 1, size - 2, size - 2); graphics.SetClip(circle); if (!string.IsNullOrWhiteSpace(imagePath)) { var full = Application.MapPath(imagePath); if (File.Exists(full)) { using var source = Image.FromFile(full); graphics.DrawImage(source, new Rectangle(0, 0, size, size)); return bitmap; } } using (var bg = new SolidBrush(Color.FromArgb(139, 61, 173))) graphics.FillEllipse(bg, 0, 0, size, size); using (var person = new SolidBrush(Color.FromArgb(233, 221, 240))) { graphics.FillEllipse(person, 34, 20, 28, 28); graphics.FillEllipse(person, 19, 53, 58, 48); } return bitmap; }
    private bool IsRecentArticle(string value) { if (DateTime.TryParse(value, out var dt)) return dt >= DateTime.Today.AddDays(-7); return false; }

    private class UserItem { public int Id { get; set; } public string Name { get; set; } = ""; public string Email { get; set; } = ""; public string Role { get; set; } = "پژوهشگر"; public string Password { get; set; } = ""; public string ImagePath { get; set; } = ""; }
    private class Article { public int Id { get; set; } public string Title { get; set; } = ""; public string Authors { get; set; } = ""; public int Year { get; set; } public string Category { get; set; } = ""; public string Visibility { get; set; } = "خصوصی"; public string Status { get; set; } = "Active"; public int OwnerId { get; set; } public string Doi { get; set; } = ""; public string File { get; set; } = ""; public string CreatedAt { get; set; } = ""; }
    private class Share { public int Id { get; set; } public int ArticleId { get; set; } public string From { get; set; } = ""; public string To { get; set; } = ""; public string Level { get; set; } = "Read"; public string Status { get; set; } = "Active"; public string SharedSummaryTitles { get; set; } = ""; }
    private class ReadingItem { public int ArticleId { get; set; } public int UserId { get; set; } = 1; public string Title { get; set; } = ""; public string State { get; set; } = "ToRead"; }
    private class SummaryItem { public int ArticleId { get; set; } public string Title { get; set; } = ""; public string Text { get; set; } = ""; public bool Shared { get; set; } public int OwnerId { get; set; } = 1; }
    private class NoteItem { public int ArticleId { get; set; } public int OwnerId { get; set; } = 1; public string Text { get; set; } = ""; }
    private class CommentItem { public int ArticleId { get; set; } public string Author { get; set; } = ""; public string Text { get; set; } = ""; public string Date { get; set; } = ""; }
    private class FeedbackItem { public int ArticleId { get; set; } public int UserId { get; set; } = 1; public string Section { get; set; } = ""; public int Score { get; set; } public string Text { get; set; } = ""; }
    private class NotificationItem { public string Title { get; set; } = ""; public string Text { get; set; } = ""; public bool Read { get; set; } public string RecipientEmail { get; set; } = ""; }
}
