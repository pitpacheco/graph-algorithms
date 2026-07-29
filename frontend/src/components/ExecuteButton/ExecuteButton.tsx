interface Props {
    onClick: () => void;
}

export default function ExecuteButton({
    onClick
}: Props) {
    return (
        <button onClick={onClick}>Ejecutar</button>
    );
}