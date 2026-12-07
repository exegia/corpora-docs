/// Statistics for one node type.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct NodeTypeCount {
    /// Node type name.
    #[serde(rename = "type")]
    pub r#type: String,
    /// Number of nodes.
    pub count: i64,
    /// Average slot count.
    pub avg_slots: Option<f64>,
    /// True for the slot type.
    pub is_slot: Option<bool>,
}
