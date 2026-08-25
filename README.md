Random Update

A calm, offline-first habit and mood tracker built with .NET MAUI and C#. Log daily habits, rate your mood, and see how the two connect over time — all stored locally on your device.

Show Image Show Image Show Image

Overview

Random Update is a personal habit and mood tracker designed to be simple, private, and fast. There's no sign-in, no cloud sync, and no ads — everything lives in a local SQLite database on your device. The goal is a lightweight daily ritual: check off your habits, rate your mood, and glance back at your history whenever you want.

This project was built as a hands-on exercise in cross-platform mobile development with .NET MAUI, focusing on clean MVVM architecture, dependency injection, and local data persistence.

Features
Daily habit tracking — add, edit, and archive habits; check them off each day
Mood logging — rate your day on a 1–5 scale with an optional note
Streak counts — see your current consecutive-day streak per habit
History calendar — browse past months and tap any day to see what happened
Dark mode — light, dark, or system-default theme, saved between launches
Fully offline — all data stored locally with SQLite; no account or internet required
Empty, loading, and error states throughout, so the app never fails silently
Screenshots

(Add screenshots here once available — e.g. Today screen, Habits list with streaks, History calendar, Settings)

Tech Stack
Layer	Technology
Framework	.NET 8, .NET MAUI
Language	C#
Architecture	MVVM (Model-View-ViewModel)
Local Database	SQLite via sqlite-net-pcl
MVVM Toolkit	CommunityToolkit.Mvvm (source-generated ObservableProperty / RelayCommand)
Navigation	.NET MAUI Shell (bottom tabs + route-based navigation)
Dependency Injection	Built-in Microsoft.Extensions.DependencyInjection via MauiProgram.cs
Local Settings	Preferences API (theme choice)
Architecture

The project follows a standard MVVM structure to keep UI, logic, and data access cleanly separated:

RandomUpdate/

├── Models/          # Plain data classes: Habit, HabitEntry, MoodEntry

├── Data/            # (Reserved for future data-layer extensions)

├── Services/        # DatabaseService (SQLite access), ThemeService (theme persistence)
├── ViewModels/       # One ViewModel per screen, using ObservableObject + RelayCommand

├── Views/           # XAML pages: TodayPage, HabitsPage, AddEditHabitPage,
│                    #   HistoryPage, DayDetailPage, SettingsPage

├── AppShell.xaml    # Shell navigation: TabBar + registered routes

└── MauiProgram.cs   # DI container setup

Data model:

Habit — a trackable habit (name, color, icon, archived flag)
HabitEntry — a daily completion record, linked to Habit via HabitId
MoodEntry — one mood rating + optional note per calendar day (unique per date)

Each SaveXAsync method in DatabaseService performs an upsert (insert if new, update if existing), keeping the ViewModels simple — they don't need to know whether they're creating or editing.

Navigation

Built entirely with .NET MAUI Shell:

Bottom tabs: Today · History · Habits
Header icon (gear, on Today): opens Settings
Route-based push navigation: Add/Edit Habit and Day Detail are reached via Shell.Current.GoToAsync(...), registered with Routing.RegisterRoute
Key Learnings

Building this app surfaced a few real-world .NET MAUI lessons worth highlighting for anyone reviewing this project:

Source generators need a valid project file. CommunityToolkit.Mvvm's [ObservableProperty] and [RelayCommand] attributes rely on compile-time source generation — a malformed .csproj or missing WindowsSdkPackageVersion silently breaks generation, producing confusing cascades of unrelated-looking compiler errors.
Application.Current isn't available until the app is constructed. Applying a saved theme too early (e.g. right after MauiApp.CreateBuilder().Build()) throws a NullReferenceException; it needs to happen inside App's constructor instead.
Native controls can swallow gestures on some platforms. A TapGestureRecognizer layered on top of a CheckBox worked on Windows but was unreliable on Android, since CheckBox handles its own touch input natively. Using the control's own CheckedChanged event is the more portable, reliable approach.
Fire-and-forget async commands can fail silently. Wrapping database calls in try/catch with a visible DisplayAlert turned invisible platform-specific failures into diagnosable errors.
Getting Started
Prerequisites
Visual Studio 2022 (17.8 or later) with the .NET Multi-platform App UI development workload
.NET 8 SDK
An Android emulator, physical Android device (with Developer Mode + USB debugging enabled), or Windows for local testing
Running the app
Clone the repository:
   git clone https://github.com/MihlaliMandoyi-hub/random-update.git
Open RandomUpdate.sln in Visual Studio.
Wait for NuGet packages to restore.
Select your target (Windows Machine or an Android emulator/device) from the toolbar.
Press F5 to build and run.

No configuration, API keys, or accounts are required — the app creates its local SQLite database on first launch.

Roadmap

Planned or possible future additions:

 Daily reminder notifications (Android local notifications)
 Edit past days directly from the History detail view
 "Longest streak ever" stat, in addition to current streak
 Habit reordering and categories/tags
 Data export/backup (CSV or JSON)
License

This is a personal portfolio project. Feel free to explore the code for learning purposes.
