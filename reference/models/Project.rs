/// A scholarly project; scriptural types require languages (FR-006), categorized types require a category (FR-007).
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Project {
    /// Project identity.
    pub id: uuid::Uuid,
    /// Project name.
    pub name: String,
    /// Project description.
    pub description: Option<String>,
    /// Workflow status.
    pub status: ProjectStatus,
    /// Document type that drives conversion.
    #[serde(rename = "type")]
    pub r#type: Option<DocumentType>,
    /// Source languages for scriptural types; empty when not applicable.
    pub language: Option<Vec<LanguageType>>,
    /// Content category for categorized types.
    pub category: Option<CategoryType>,
    /// Creating user; never null (FR-015).
    pub creator_id: uuid::Uuid,
    /// Owning organization.
    pub organization_id: Option<uuid::Uuid>,
    /// Creation time.
    pub created_at: chrono::DateTime<chrono::Utc>,
    /// Last update time.
    pub updated_at: chrono::DateTime<chrono::Utc>,
}
