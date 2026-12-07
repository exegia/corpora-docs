/// Classification of textual works.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub enum BookType {
    /// `bible`
    #[serde(rename = "bible")]
    Bible,
    /// `commentary`
    #[serde(rename = "commentary")]
    Commentary,
    /// `lexicon`
    #[serde(rename = "lexicon")]
    Lexicon,
    /// `biography`
    #[serde(rename = "biography")]
    Biography,
    /// `review`
    #[serde(rename = "review")]
    Review,
    /// `manuscript`
    #[serde(rename = "manuscript")]
    Manuscript,
    /// `tanakh`
    #[serde(rename = "tanakh")]
    Tanakh,
    /// `quran`
    #[serde(rename = "quran")]
    Quran,
    /// `apocrypha`
    #[serde(rename = "apocrypha")]
    Apocrypha,
    /// `regular`
    #[serde(rename = "regular")]
    Regular,
}
