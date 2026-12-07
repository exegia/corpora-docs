/// Licence attached to a project. agreed_at pairs with agreed_by_user_id under a check constraint; pending exactly when agreed_at is null.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct ProjectLicense {
    /// Project.
    pub project_id: uuid::Uuid,
    /// Licence.
    pub licence_id: String,
    /// Agreement timestamp; null while pending.
    pub agreed_at: Option<chrono::DateTime<chrono::Utc>>,
    /// Agreeing user; null together with agreed_at.
    pub agreed_by_user_id: Option<uuid::Uuid>,
}
