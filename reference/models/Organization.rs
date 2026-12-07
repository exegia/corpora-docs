/// Organization or institution owning projects.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Organization {
    /// Organization identity.
    pub id: uuid::Uuid,
    /// Organization name.
    pub name: String,
    /// Organization website.
    pub website: Option<String>,
    /// Creation time.
    pub created_at: chrono::DateTime<chrono::Utc>,
}
