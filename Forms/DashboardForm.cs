using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartHomeScada.Forms
{
    public class DashboardForm : Form
    {
        // Living room light
        private Button btnToggleLight;
        private Label lblLightStatus;
        private Panel pnlLightIndicator;
        private bool lightOn = false;

        // Front door lock
        private Button btnToggleDoorLock;
        private Button btnForcedEntry;
        private Button btnClearForcedEntry;
        private Label lblDoorLockStatus;
        private Label lblForcedEntryStatus;
        private bool doorLocked = true;
        private bool forcedEntry = false;

        // Doorbell
        private Button btnRingDoorbell;
        private Button btnAckDoorbell;
        private CheckBox chkMuteDoorbell;
        private Label lblDoorbellStatus;
        private Timer doorbellTimer;
        private int doorbellSecondsLeft = 0;
        private bool doorbellRinging = false;

        // Smoke sensor
        private Button btnToggleSmokeSensor;
        private Label lblSmokeSensorStatus;
        private TrackBar trackCo2;
        private TrackBar trackCo2Threshold;
        private Label lblCo2Value;
        private Label lblCo2Threshold;
        private bool smokeSensorOn = false;

        // Thermometer
        private TrackBar trackTemperature;
        private Label lblTemperatureValue;
        private Label lblTemperatureStatus;

        // Garage door
        private Button btnToggleGarage;
        private Label lblGarageStatus;
        private bool garageOpen = false;

        // Smart plug
        private Button btnTogglePlug;
        private Label lblPlugStatus;
        private bool plugOn = false;

        // Logging
        private TextBox txtLog;

        public DashboardForm()
        {
            InitializeComponent();
            InitializeDoorbellTimer();
        }

        private void InitializeComponent()
        {
            Text = "SmartHome SCADA - Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1150, 720);
            BackColor = Color.FromArgb(18, 25, 38);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

            // Title
            var lblTitle = new Label
            {
                Text = "SmartHome SCADA Dashboard",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            Controls.Add(lblTitle);

            var lblSubtitle = new Label
            {
                Text = "Control panel + live status + activity log",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                AutoSize = true,
                Location = new Point(24, 48),
                ForeColor = Color.LightGray
            };
            Controls.Add(lblSubtitle);

            // Panels / group boxes
            var grpLight = CreateGroupBox("Living Room Light", 20, 80, 260, 160);
            var grpDoorLock = CreateGroupBox("Front Door Lock", 300, 80, 260, 200);
            var grpDoorbell = CreateGroupBox("Doorbell", 580, 80, 260, 200);
            var grpSmoke = CreateGroupBox("Smoke Sensor / CO₂", 860, 80, 260, 280);
            var grpThermo = CreateGroupBox("Thermostat", 20, 260, 260, 200);
            var grpGarage = CreateGroupBox("Garage Door", 300, 300, 260, 160);
            var grpPlug = CreateGroupBox("Smart Plug", 580, 300, 260, 160);

            Controls.Add(grpLight);
            Controls.Add(grpDoorLock);
            Controls.Add(grpDoorbell);
            Controls.Add(grpSmoke);
            Controls.Add(grpThermo);
            Controls.Add(grpGarage);
            Controls.Add(grpPlug);

            // Light controls
            pnlLightIndicator = new Panel
            {
                Size = new Size(40, 40),
                Location = new Point(20, 30),
                BackColor = Color.DimGray,
                BorderStyle = BorderStyle.FixedSingle
            };
            grpLight.Controls.Add(pnlLightIndicator);

            var lblLightCaption = new Label
            {
                Text = "Lamp status:",
                Location = new Point(80, 40),
                AutoSize = true
            };
            grpLight.Controls.Add(lblLightCaption);

            lblLightStatus = new Label
            {
                Text = "OFF",
                Location = new Point(160, 40),
                AutoSize = true,
                ForeColor = Color.LightGray
            };
            grpLight.Controls.Add(lblLightStatus);

            btnToggleLight = new Button
            {
                Text = "Toggle Light",
                Location = new Point(20, 90),
                Size = new Size(200, 35),
                BackColor = Color.FromArgb(255, 204, 0),
                FlatStyle = FlatStyle.Flat
            };
            btnToggleLight.FlatAppearance.BorderSize = 0;
            btnToggleLight.Click += BtnToggleLight_Click;
            grpLight.Controls.Add(btnToggleLight);

            // Door lock controls
            lblDoorLockStatus = new Label
            {
                Text = "Locked",
                Location = new Point(20, 35),
                AutoSize = true
            };
            grpDoorLock.Controls.Add(lblDoorLockStatus);

            btnToggleDoorLock = new Button
            {
                Text = "Lock / Unlock",
                Location = new Point(20, 65),
                Size = new Size(200, 30),
                BackColor = Color.FromArgb(0, 153, 204),
                FlatStyle = FlatStyle.Flat
            };
            btnToggleDoorLock.FlatAppearance.BorderSize = 0;
            btnToggleDoorLock.Click += BtnToggleDoorLock_Click;
            grpDoorLock.Controls.Add(btnToggleDoorLock);

            btnForcedEntry = new Button
            {
                Text = "Simulate Forced Entry",
                Location = new Point(20, 105),
                Size = new Size(200, 30),
                BackColor = Color.FromArgb(204, 0, 0),
                FlatStyle = FlatStyle.Flat
            };
            btnForcedEntry.FlatAppearance.BorderSize = 0;
            btnForcedEntry.Click += BtnForcedEntry_Click;
            grpDoorLock.Controls.Add(btnForcedEntry);

            btnClearForcedEntry = new Button
            {
                Text = "Clear Forced Entry",
                Location = new Point(20, 145),
                Size = new Size(200, 30),
                BackColor = Color.FromArgb(51, 153, 102),
                FlatStyle = FlatStyle.Flat
            };
            btnClearForcedEntry.FlatAppearance.BorderSize = 0;
            btnClearForcedEntry.Click += BtnClearForcedEntry_Click;
            grpDoorLock.Controls.Add(btnClearForcedEntry);

            lblForcedEntryStatus = new Label
            {
                Text = "No forced entry detected.",
                Location = new Point(20, 185),
                AutoSize = true,
                ForeColor = Color.LightGray
            };
            grpDoorLock.Controls.Add(lblForcedEntryStatus);

            // Doorbell controls
            lblDoorbellStatus = new Label
            {
                Text = "Idle",
                Location = new Point(20, 35),
                AutoSize = true,
                ForeColor = Color.LightGray
            };
            grpDoorbell.Controls.Add(lblDoorbellStatus);

            btnRingDoorbell = new Button
            {
                Text = "Ring Doorbell",
                Location = new Point(20, 65),
                Size = new Size(200, 30),
                BackColor = Color.FromArgb(255, 128, 0),
                FlatStyle = FlatStyle.Flat
            };
            btnRingDoorbell.FlatAppearance.BorderSize = 0;
            btnRingDoorbell.Click += BtnRingDoorbell_Click;
            grpDoorbell.Controls.Add(btnRingDoorbell);

            btnAckDoorbell = new Button
            {
                Text = "Acknowledge",
                Location = new Point(20, 105),
                Size = new Size(95, 30),
                BackColor = Color.FromArgb(51, 153, 102),
                FlatStyle = FlatStyle.Flat
            };
            btnAckDoorbell.FlatAppearance.BorderSize = 0;
            btnAckDoorbell.Click += BtnAckDoorbell_Click;
            grpDoorbell.Controls.Add(btnAckDoorbell);

            chkMuteDoorbell = new CheckBox
            {
                Text = "Mute",
                Location = new Point(135, 110),
                AutoSize = true
            };
            grpDoorbell.Controls.Add(chkMuteDoorbell);

            var lblDoorbellInfo = new Label
            {
                Text = "Rings for 3 seconds.\nMuted = no audible alert.",
                Location = new Point(20, 145),
                AutoSize = true,
                ForeColor = Color.LightGray
            };
            grpDoorbell.Controls.Add(lblDoorbellInfo);

            // Smoke sensor controls
            lblSmokeSensorStatus = new Label
            {
                Text = "OFF",
                Location = new Point(20, 30),
                AutoSize = true,
                ForeColor = Color.LightGray
            };
            grpSmoke.Controls.Add(lblSmokeSensorStatus);

            btnToggleSmokeSensor = new Button
            {
                Text = "Toggle Smoke Sensor",
                Location = new Point(20, 55),
                Size = new Size(200, 30),
                BackColor = Color.FromArgb(153, 102, 255),
                FlatStyle = FlatStyle.Flat
            };
            btnToggleSmokeSensor.FlatAppearance.BorderSize = 0;
            btnToggleSmokeSensor.Click += BtnToggleSmokeSensor_Click;
            grpSmoke.Controls.Add(btnToggleSmokeSensor);

            var lblCo2Label = new Label
            {
                Text = "CO₂ level (ppm):",
                Location = new Point(20, 95),
                AutoSize = true
            };
            grpSmoke.Controls.Add(lblCo2Label);

            trackCo2 = new TrackBar
            {
                Minimum = 0,
                Maximum = 1000,
                TickFrequency = 100,
                LargeChange = 50,
                SmallChange = 10,
                Location = new Point(20, 115),
                Width = 200
            };
            trackCo2.Scroll += TrackCo2_Scroll;
            grpSmoke.Controls.Add(trackCo2);

            lblCo2Value = new Label
            {
                Text = "0 ppm",
                Location = new Point(20, 145),
                AutoSize = true
            };
            grpSmoke.Controls.Add(lblCo2Value);

            var lblCo2ThresholdLabel = new Label
            {
                Text = "Auto-on threshold:",
                Location = new Point(20, 175),
                AutoSize = true
            };
            grpSmoke.Controls.Add(lblCo2ThresholdLabel);

            trackCo2Threshold = new TrackBar
            {
                Minimum = 100,
                Maximum = 1000,
                TickFrequency = 100,
                LargeChange = 50,
                SmallChange = 10,
                Location = new Point(20, 195),
                Width = 200,
                Value = 400
            };
            trackCo2Threshold.Scroll += TrackCo2Threshold_Scroll;
            grpSmoke.Controls.Add(trackCo2Threshold);

            lblCo2Threshold = new Label
            {
                Text = "Auto-on at ≥ 400 ppm",
                Location = new Point(20, 225),
                AutoSize = true
            };
            grpSmoke.Controls.Add(lblCo2Threshold);

            var lblSmokeHint = new Label
            {
                Text = "Sensor auto-activates when\nCO₂ level meets the threshold.",
                Location = new Point(20, 250),
                AutoSize = true,
                ForeColor = Color.LightGray
            };
            grpSmoke.Controls.Add(lblSmokeHint);

            // Thermostat controls
            var lblThermoLabel = new Label
            {
                Text = "Temperature (°C):",
                Location = new Point(20, 30),
                AutoSize = true
            };
            grpThermo.Controls.Add(lblThermoLabel);

            trackTemperature = new TrackBar
            {
                Minimum = 10,
                Maximum = 35,
                TickFrequency = 5,
                LargeChange = 2,
                SmallChange = 1,
                Location = new Point(20, 50),
                Width = 200,
                Value = 22
            };
            trackTemperature.Scroll += TrackTemperature_Scroll;
            grpThermo.Controls.Add(trackTemperature);

            lblTemperatureValue = new Label
            {
                Text = "22 °C",
                Location = new Point(20, 80),
                AutoSize = true
            };
            grpThermo.Controls.Add(lblTemperatureValue);

            lblTemperatureStatus = new Label
            {
                Text = "Comfortable",
                Location = new Point(20, 110),
                AutoSize = true,
                ForeColor = Color.LightGreen
            };
            grpThermo.Controls.Add(lblTemperatureStatus);

            var lblThermoHint = new Label
            {
                Text = "Too cold < 18 °C\nToo hot > 26 °C",
                Location = new Point(20, 140),
                AutoSize = true,
                ForeColor = Color.LightGray
            };
            grpThermo.Controls.Add(lblThermoHint);

            // Garage door controls
            lblGarageStatus = new Label
            {
                Text = "Closed",
                Location = new Point(20, 30),
                AutoSize = true
            };
            grpGarage.Controls.Add(lblGarageStatus);

            btnToggleGarage = new Button
            {
                Text = "Open / Close",
                Location = new Point(20, 60),
                Size = new Size(200, 30),
                BackColor = Color.FromArgb(0, 153, 153),
                FlatStyle = FlatStyle.Flat
            };
            btnToggleGarage.FlatAppearance.BorderSize = 0;
            btnToggleGarage.Click += BtnToggleGarage_Click;
            grpGarage.Controls.Add(btnToggleGarage);

            // Smart plug controls
            lblPlugStatus = new Label
            {
                Text = "OFF",
                Location = new Point(20, 30),
                AutoSize = true
            };
            grpPlug.Controls.Add(lblPlugStatus);

            btnTogglePlug = new Button
            {
                Text = "Toggle Power",
                Location = new Point(20, 60),
                Size = new Size(200, 30),
                BackColor = Color.FromArgb(255, 102, 178),
                FlatStyle = FlatStyle.Flat
            };
            btnTogglePlug.FlatAppearance.BorderSize = 0;
            btnTogglePlug.Click += BtnTogglePlug_Click;
            grpPlug.Controls.Add(btnTogglePlug);

            // Log box
            var lblLogTitle = new Label
            {
                Text = "Activity Log",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 480)
            };
            Controls.Add(lblLogTitle);

            txtLog = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Location = new Point(20, 505),
                Size = new Size(1100, 150),
                ReadOnly = true,
                BackColor = Color.FromArgb(10, 10, 20),
                ForeColor = Color.LightGray
            };
            Controls.Add(txtLog);

            // Initialize initial values
            UpdateLightDisplay();
            UpdateDoorLockDisplay();
            UpdateSmokeSensorDisplay();
            UpdateTemperatureDisplay();
            UpdateGarageDisplay();
            UpdatePlugDisplay();

            Log("Dashboard initialized.");
        }

        private GroupBox CreateGroupBox(string title, int x, int y, int width, int height)
        {
            return new GroupBox
            {
                Text = title,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = Color.FromArgb(28, 36, 52),
                ForeColor = Color.White
            };
        }

        private void InitializeDoorbellTimer()
        {
            doorbellTimer = new Timer();
            doorbellTimer.Interval = 1000; // 1 second
            doorbellTimer.Tick += DoorbellTimer_Tick;
        }

        // -------------- Light logic --------------
        private void BtnToggleLight_Click(object? sender, EventArgs e)
        {
            lightOn = !lightOn;
            UpdateLightDisplay();
            Log($"Living room light turned {(lightOn ? "ON" : "OFF")}.");
        }

        private void UpdateLightDisplay()
        {
            if (pnlLightIndicator != null && lblLightStatus != null)
            {
                pnlLightIndicator.BackColor = lightOn ? Color.Yellow : Color.DimGray;
                lblLightStatus.Text = lightOn ? "ON" : "OFF";
                lblLightStatus.ForeColor = lightOn ? Color.LightYellow : Color.LightGray;
            }
        }

        // -------------- Door lock logic --------------
        private void BtnToggleDoorLock_Click(object? sender, EventArgs e)
        {
            doorLocked = !doorLocked;
            UpdateDoorLockDisplay();
            Log($"Front door {(doorLocked ? "locked" : "unlocked")} by user.");
        }

        private void BtnForcedEntry_Click(object? sender, EventArgs e)
        {
            forcedEntry = true;
            lblForcedEntryStatus.Text = "FORCED ENTRY DETECTED!";
            lblForcedEntryStatus.ForeColor = Color.OrangeRed;

            if (!doorLocked)
            {
                doorLocked = true;
                UpdateDoorLockDisplay();
                Log("Forced entry detected: front door auto-locked.");
            }
            else
            {
                Log("Forced entry detected (door was already locked).");
            }
        }

        private void BtnClearForcedEntry_Click(object? sender, EventArgs e)
        {
            if (forcedEntry)
            {
                forcedEntry = false;
                lblForcedEntryStatus.Text = "No forced entry detected.";
                lblForcedEntryStatus.ForeColor = Color.LightGray;
                Log("Forced entry alert cleared.");
            }
        }

        private void UpdateDoorLockDisplay()
        {
            if (lblDoorLockStatus != null)
            {
                lblDoorLockStatus.Text = doorLocked ? "Locked" : "Unlocked";
                lblDoorLockStatus.ForeColor = doorLocked ? Color.LightGreen : Color.Gold;
            }
        }

        // -------------- Doorbell logic --------------
        private void BtnRingDoorbell_Click(object? sender, EventArgs e)
        {
            if (chkMuteDoorbell.Checked)
            {
                Log("Doorbell pressed but muted.");
                lblDoorbellStatus.Text = "Muted";
                lblDoorbellStatus.ForeColor = Color.LightGray;
                return;
            }

            doorbellRinging = true;
            doorbellSecondsLeft = 3;
            doorbellTimer.Start();
            lblDoorbellStatus.Text = "Doorbell RINGING...";
            lblDoorbellStatus.ForeColor = Color.Yellow;
            Log("Doorbell ringing.");
        }

        private void BtnAckDoorbell_Click(object? sender, EventArgs e)
        {
            if (doorbellRinging)
            {
                StopDoorbell("Doorbell acknowledged by user.");
            }
        }

        private void DoorbellTimer_Tick(object? sender, EventArgs e)
        {
            if (!doorbellRinging) return;

            doorbellSecondsLeft--;
            if (doorbellSecondsLeft <= 0)
            {
                StopDoorbell("Doorbell auto-stopped after 3 seconds.");
            }
        }

        private void StopDoorbell(string reason)
        {
            doorbellRinging = false;
            doorbellTimer.Stop();
            lblDoorbellStatus.Text = "Idle";
            lblDoorbellStatus.ForeColor = Color.LightGray;
            Log(reason);
        }

        // -------------- Smoke sensor logic --------------
        private void BtnToggleSmokeSensor_Click(object? sender, EventArgs e)
        {
            smokeSensorOn = !smokeSensorOn;
            UpdateSmokeSensorDisplay();
            Log($"Smoke sensor manually turned {(smokeSensorOn ? "ON" : "OFF")}.");
        }

        private void TrackCo2_Scroll(object? sender, EventArgs e)
        {
            lblCo2Value.Text = $"{trackCo2.Value} ppm";

            int co2 = trackCo2.Value;
            int threshold = trackCo2Threshold.Value;

            // Auto-ON
            if (co2 >= threshold && !smokeSensorOn)
            {
                smokeSensorOn = true;
                Log("Smoke sensor auto-activated due to high CO₂ level.");
            }

            // Auto-OFF when levels return to normal
            if (co2 < threshold && smokeSensorOn)
            {
                smokeSensorOn = false;
                Log("Smoke sensor auto-deactivated (CO₂ levels returned to normal).");
            }

            UpdateSmokeSensorDisplay();
        }


        private void TrackCo2Threshold_Scroll(object? sender, EventArgs e)
        {
            lblCo2Threshold.Text = $"Auto-on at ≥ {trackCo2Threshold.Value} ppm";
            UpdateSmokeSensorDisplay();
        }

        private void UpdateSmokeSensorDisplay()
        {
            if (lblSmokeSensorStatus != null)
            {
                lblSmokeSensorStatus.Text = smokeSensorOn ? "ON" : "OFF";
                lblSmokeSensorStatus.ForeColor = smokeSensorOn ? Color.LightGreen : Color.LightGray;
            }
        }

        // -------------- Thermostat logic --------------
        private void TrackTemperature_Scroll(object? sender, EventArgs e)
        {
            UpdateTemperatureDisplay();
        }

        private void UpdateTemperatureDisplay()
        {
            int temp = trackTemperature.Value;
            lblTemperatureValue.Text = $"{temp} °C";

            if (temp < 18)
            {
                lblTemperatureStatus.Text = "Too cold";
                lblTemperatureStatus.ForeColor = Color.SkyBlue;
                Log($"Temperature set to {temp} °C (too cold).");
            }
            else if (temp > 26)
            {
                lblTemperatureStatus.Text = "Too hot";
                lblTemperatureStatus.ForeColor = Color.OrangeRed;
                Log($"Temperature set to {temp} °C (too hot).");
            }
            else
            {
                lblTemperatureStatus.Text = "Comfortable";
                lblTemperatureStatus.ForeColor = Color.LightGreen;
            }
        }

        // -------------- Garage door logic --------------
        private void BtnToggleGarage_Click(object? sender, EventArgs e)
        {
            garageOpen = !garageOpen;
            UpdateGarageDisplay();
            Log($"Garage door {(garageOpen ? "opened" : "closed")}.");
        }

        private void UpdateGarageDisplay()
        {
            lblGarageStatus.Text = garageOpen ? "Open" : "Closed";
            lblGarageStatus.ForeColor = garageOpen ? Color.LightGreen : Color.LightGray;
        }

        // -------------- Smart plug logic --------------
        private void BtnTogglePlug_Click(object? sender, EventArgs e)
        {
            plugOn = !plugOn;
            UpdatePlugDisplay();
            Log($"Smart plug turned {(plugOn ? "ON" : "OFF")}.");
        }

        private void UpdatePlugDisplay()
        {
            lblPlugStatus.Text = plugOn ? "ON" : "OFF";
            lblPlugStatus.ForeColor = plugOn ? Color.LightGreen : Color.LightGray;
        }

        // -------------- Logging --------------
        private void Log(string message)
        {
            if (txtLog == null) return;

            string line = $"{DateTime.Now:HH:mm:ss} - {message}";
            txtLog.AppendText(line + Environment.NewLine);
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();
        }
    }
}
