import { useState, useEffect } from "react";

interface Props {
    open: boolean;
    source: string;
    target: string;
    onCancel: () => void;
    onConfirm: (weight: number) => void;
}

export  default function EdgeWeightModal({
    open,
    source,
    target,
    onCancel,
    onConfirm,
}: Props) {
    
    if(!open)
        return null;
    
    const [weight, setWeight] = useState(1);
    useEffect(() => {
        if(open){
            setWeight(1);
        }
    }, [open]);

   

    return (
        <div className="modal-overlay">
            <div className="modal">
                <h2>New Edge</h2>
                <p>
                    {source} → {target}
                </p>
                <label>
                    Weight
                </label>
                <input
                    type="number"
                    min={1}
                    value={weight}
                    onChange={
                        (e) => setWeight(Number(e.target.value))}
                />
                <div className="modal-buttons">
                    <button onClick={onCancel}>Cancel</button>
                    <button onClick={() => {
                        if(weight <= 0)
                            return;
                        
                        onConfirm(weight)}
                    } 
                    >Confirm</button>
                </div>
            </div>
        </div>
    );
}