/** GET .../versions row - history.yml. */
export interface CorpusVersion {
  /** Version id. */
  id: string
  /** Version label. */
  label: string
  /** Version title. */
  title: string
  /** Version timestamp. */
  at: string
  /** True for the current version. */
  current: boolean
  /** Snapshot storage key. */
  snapshotKey: string | null
  /** Changed files. */
  files: CorpusVersionFile[] | null
  /** Version notes. */
  notes: string[] | null
}
