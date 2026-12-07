/** One changed file in a corpus version. */
export interface CorpusVersionFile {
  /** File path. */
  path: string
  /** Change kind. */
  kind: VersionFileKind
}
