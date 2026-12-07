/// Directory user with profile fields.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct User {
    /// User identity.
    pub id: uuid::Uuid,
    /// Handle used in mentions and links, without the @.
    pub username: String,
    /// Email address.
    pub email: String,
    /// Full name, shown across Corpora.
    pub name: Option<String>,
    /// Portrait image URL; the UI falls back to initials.
    pub avatar_url: Option<String>,
    /// One of VOCATIONS, or a value written before the list existed.
    pub vocation: Option<String>,
    /// One of TRADITIONS, or a value written before the list existed.
    pub tradition: Option<String>,
    /// Working languages, freeform.
    pub languages: Option<String>,
    /// Institution or society.
    pub affiliation: Option<String>,
    /// Personal or academic site, without the scheme.
    pub website: Option<String>,
    /// Short profile summary.
    pub bio: Option<String>,
    /// Account creation time.
    pub created_at: chrono::DateTime<chrono::Utc>,
    /// Last profile update.
    pub updated_at: Option<chrono::DateTime<chrono::Utc>>,
}
