import "./Modal.css";

export default function Modal({ title, open, onClose, children }) {
  if (!open) return null;

  function onOverlayClick(e) {
    
    if (e.target === e.currentTarget) onClose();
  }

  return (
    <div className="modalOverlay" onMouseDown={onOverlayClick}>
      <div className="modalBox" role="dialog" aria-modal="true" aria-label={title}>
        <div className="modalHeader">
          <h3 className="modalTitle">{title}</h3>
          <button className="modalClose" onClick={onClose} aria-label="Close">
            ✕
          </button>
        </div>
        <div className="modalBody">{children}</div>
      </div>
    </div>
  );
}
