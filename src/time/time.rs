use chrono::*;

pub fn hms_time() -> String {
    return Local::now().format("%H:%M:%S").to_string();
}
